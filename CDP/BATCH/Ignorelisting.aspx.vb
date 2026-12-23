

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class Ignorelist
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "CDP Ignore Listing"

            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("IgnoreListing.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '

                            Me.dgcdp.CurrentPageIndex = 0
                            dgcdp.PagerStyle.Mode = PagerMode.NumericPages
                            dgcdp.PageSize = 16 'PAGE_SIZE
                            dgcdp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            BindBranch()
                            BindCustomer(-1)
                            BindBillCustomer()
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(0).Selected = True
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            BindCDP("branchname")
                            txtpickupdate.Text = objcommon.getBritishFormatDate(Now())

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
        Private Sub BindBillCustomer()
            Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
            O.OrderBy = "order by billtocustomer"
            ddlbilltocust.DataSource = O.GetCitCustomer(True)
            ddlbilltocust.DataBind()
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
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub

        '******************************
        'Binds a Data Grid '
        '******************************
        Private Overloads Sub BindCDP(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.IgnoreListing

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

            Dim Getstop As ArrayList = Obj.GetIgnoreStop(False)

            dgcdp.DataSource = Getstop
            dgcdp.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, Getstop.Count)
            'Obj.Dispose()

        End Sub 'BindATM

        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcdp.PageIndexChanged
            dgcdp.CurrentPageIndex = e.NewPageIndex
            Call BindCDP(Nothing)
        End Sub 'dgtm_PageIndexChanged
       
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
        Public Sub dgcdp_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcdp.DeleteCommand
            Dim cdpid As String
            Dim Obj As New BrinksArya.BusinessLogicLayer.IgnoreListing
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            cdpid = dgcdp.DataKeys(e.Item.ItemIndex)

            Try
                Obj.cdpid = cdpid
                ExceptionId = Obj.RollBack
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindCDP(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Dim objc As New BrinksArya.BusinessLogicLayer.Common

                objc.Dispose()
                Obj.Dispose()
                ObjCommon.Dispose()
                ObjCommon.UpdateAllXml()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub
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


                If Not txtpickupdate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE pickupdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtpickupdate.Text)) & " '") Else strQuery.Append(" and pickupdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtpickupdate.Text.Trim)) & " '")
                End If
               
                If Convert.ToInt32(ddlbilltocust.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & ObjCommon.StringHandler(ddlbilltocust.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid =" & ObjCommon.StringHandler(ddlbilltocust.SelectedItem.Value))

                End If





                lblsearch.Text = strQuery.ToString

                Call BindCDP(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************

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
        Private Sub dgcdp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit, hllock As HyperLink
            Dim hladd As HyperLink
            Dim lblcdpid As String
            Dim atmid, statusid As Integer
            Dim lbldslip, lblphy As String
            Dim txtdiff As Label

            Dim hlview As HyperLink
            Dim imgdt As HtmlImage

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    'FindControl() finds a control in the datagrid'
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    hladd.ToolTip = "Add Ignore Pickup"

                Case ListItemType.Item

                    'FindControl() finds a control in the datagrid'
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                    
                    ' hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'hledit.ToolTip = "Edit Information"
                    'hledit.Attributes.Add("href", "javascript:viewcit(2, '" & lblcdpid & "');")
                    'imgdt = CType(e.Item.FindControl("imgdt"), HtmlImage)
                    'imgdt.Attributes.Add("OnClick", "FillTableNotify('" & lblcdpid & "','oDiv','" & imgdt.ClientID & "','" & AJXPATH_52 & "','" & METHOD & "')")



                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                    'lbldslip = CType(e.Item.FindControl("lbldslip"), Label).Text
                    'lblphy = CType(e.Item.FindControl("lblphy"), Label).Text
                    'txtdiff = CType(e.Item.FindControl("txtdiff"), Label)
                    'txtdiff.Text = lblphy - lbldslip
                    'lblcdpid = CType(e.Item.FindControl("lblcdpid"), Label).Text
                    'hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'hledit.ToolTip = "Edit Information"
                    'hledit.Attributes.Add("href", "javascript:viewcit(2, '" & lblcdpid & "');")
                    'imgdt = CType(e.Item.FindControl("imgdt"), HtmlImage)
                    'imgdt.Attributes.Add("OnClick", "FillTableNotify('" & lblcdpid & "','oDiv','" & imgdt.ClientID & "','" & AJXPATH_52 & "','" & METHOD & "')")



            End Select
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

    End Class
End Namespace

