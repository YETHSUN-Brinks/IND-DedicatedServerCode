Imports BASS
Namespace BASS
    Partial Class PendingPickup
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Dim ddlItems As ArrayList
        Dim ddlid As ArrayList
        Dim atmlevel As String
        Public ddlindex As String = ""
        Public index As String = ""
        Protected DropDownlist As System.Web.UI.WebControls.DropDownList
        Protected Label As System.Web.UI.WebControls.Label
        Protected dgItem As DataGridItem
        Public Results() As String
        Public atmids As String
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "CDP Pending/Random Pickup"

            Try
                If Not Page.IsPostBack Then

                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("PendingPickup.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'ibsearch.Attributes.Add("onClick", "return CheckTodate(); ")
                            ' txtfromdate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txtfromdate.ClientID & "','From ');")
                            'txttodate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txttodate.ClientID & "','To ');")
                            Me.dgcdp.CurrentPageIndex = 0
                            dgcdp.PagerStyle.Mode = PagerMode.NumericPages
                            dgcdp.PageSize = PAGE_SIZE
                            dgcdp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            BindBranch()
                            BindCustomer(-1)
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(0).Selected = True
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            BindCDP("branchname")
                            lbPending.Visible = Session("ISAddPickup")
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            txttodate.Text = objcommon.getBritishFormatDate(Now())
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try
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
            Dim Obj As New BrinksArya.BusinessLogicLayer.PendingPickup
            If lblsearch.Text.Equals("") Then
                Obj.WhereClause = Session("BRANCH_IDS")
            Else
                Obj.WhereClause = lblsearch.Text
            End If
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If

            Dim GetAtm As ArrayList = Obj.GetPickup(False)

            dgcdp.DataSource = GetAtm
            dgcdp.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, GetAtm.Count)
            Obj.Dispose()

        End Sub 'BindATM
        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcdp.PageIndexChanged
            dgcdp.CurrentPageIndex = e.NewPageIndex
            Call BindCDP(Nothing)
        End Sub '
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
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                dgcdp.CurrentPageIndex = 0
                If Convert.ToInt32(ddlbranch.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                Else
                    If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(" and branchid=" & Session("branchid"))
                End If

                If Convert.ToInt32(ddlcustname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value))
                End If

                If Not txtfromdate.Text.Trim.Equals("") And Not txttodate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE pickupdate between '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & " ' and '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'") Else strQuery.Append(" and pickupdate between '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & " ' and '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'")
                End If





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

        Protected Sub dgcdp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemDataBound
            Dim ibsort As ImageButton
            Dim ddlbatch As DropDownList
            Dim customerid, branchid, pickupdate, lblbatchid As Label
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item
                    lblbatchid = CType(e.Item.FindControl("lblbatchid"), Label)
                    ddlbatch = CType(e.Item.FindControl("ddlbatch"), DropDownList)
                    customerid = CType(e.Item.FindControl("lblcustomerid"), Label)
                    branchid = CType(e.Item.FindControl("lblbranchid"), Label)
                    pickupdate = CType(e.Item.FindControl("lblpickupdate"), Label)
                    Dim O As New BrinksArya.BusinessLogicLayer.PendingPickup
                    O.branchid = branchid.Text
                    O.customerid = customerid.Text
                    O.pickupdate = objcommon.GetUSFormatDate(pickupdate.Text)
                    Dim Getbatch As DataSet = O.GetPendinBatch()
                    Dim count As Integer = Getbatch.Tables(0).Rows.Count
                    If count = 0 Then
                        ddlbatch.Visible = False
                        lblbatchid.Visible = True
                    Else
                        ddlbatch.DataSource = Getbatch
                        ddlbatch.DataBind()
                    End If

                    'If Not ddlbatch.Items.FindByValue(batchid.Text) Is Nothing Then
                    '    ddlbatch.Items.FindByValue(batchid.Text).Selected = True
                    'End If
                Case (ListItemType.AlternatingItem)
                    lblbatchid = CType(e.Item.FindControl("lblbatchid"), Label)
                    ddlbatch = CType(e.Item.FindControl("ddlbatch"), DropDownList)
                    customerid = CType(e.Item.FindControl("lblcustomerid"), Label)
                    branchid = CType(e.Item.FindControl("lblbranchid"), Label)
                    pickupdate = CType(e.Item.FindControl("lblpickupdate"), Label)
                    Dim O As New BrinksArya.BusinessLogicLayer.PendingPickup
                    O.branchid = branchid.Text
                    O.customerid = customerid.Text
                    O.pickupdate = objcommon.GetUSFormatDate(pickupdate.Text)
                    Dim Getbatch As DataSet = O.GetPendinBatch()
                    Dim count As Integer = Getbatch.Tables(0).Rows.Count
                    If count = 0 Then
                        ddlbatch.Visible = False
                        lblbatchid.Visible = True
                    Else
                        ddlbatch.DataSource = Getbatch
                        ddlbatch.DataBind()
                    End If
                    'If Not ddlbatch.Items.FindByValue(batchid.Text) Is Nothing Then
                    '    ddlbatch.Items.FindByValue(batchid.Text).Selected = True
                    'End If
            End Select
        End Sub
        Function Getids() As String
            ddlid = New ArrayList
            For Each dgItem In dgcdp.Items
                index = dgcdp.DataKeys(dgItem.ItemIndex)
                Label = dgItem.FindControl("lblcdpid")
                ddlid.Add(Label.Text)
            Next
            Results = ddlid.ToArray(GetType(String))
            atmids = String.Join(",", Results)
            Return atmids



        End Function

        Protected Sub lbPending_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbPending.ServerClick
            Dim ddl As New DropDownList
            Dim dval As Integer
            Dim Obj As New BrinksArya.BusinessLogicLayer.PendingPickup
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    For Each dgItem In dgcdp.Items
                        DropDownlist = dgItem.FindControl("ddlbatch")
                        Obj.cdpid = CType(dgItem.FindControl("lblcdpid"), Label).Text
                        Obj.batchmasterid = DropDownlist.SelectedValue.ToString
                        Obj.AddedBy = Session("UserId")
                        dval = Obj.SaveALLPickup
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        End If
                        If dval = -1 Then
                            lblmessage.Text = REC_MODIDIED
                        End If
                    Next
                End If
                BindCDP(Nothing)
            Catch ex As Exception
            End Try
        End Sub
    End Class
End Namespace
