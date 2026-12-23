Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Public Class Stops
        Inherits System.Web.UI.Page
        Protected WithEvents txtnetworkcode As TextBox
        Protected WithEvents ddlzonename As DropDownList
        'Protected WithEvents ddlcountryname As DropDownList
        Private ViewFlag As Boolean
        Private Image_Name As String = Nothing
        Private Image As String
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
            'Put user code to initialize the page here
            Dim RetValue As Integer
            Master.Page.Title = "Stops Details"
            Try
                txtnetwork.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("stops.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            SortOrder = "order by billtocustomer"
                            dgcitloc.CurrentPageIndex = 0
                            dgcitloc.PagerStyle.Mode = PagerMode.NumericPages
                            dgcitloc.PageSize = PAGE_SIZE
                            dgcitloc.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            'lblsearch.Text = " where statusid=46 "
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & "and statusid=46"
                            Call BindCitLoc("customername")
                            BindStatus()
                            Me.ddlstatus.Items.FindByValue("46").Selected = True
                            bindstatename()
                            BindCitLocyname()
                            BindBillingCust()
                            BindCustomer(-1, -1)
                            Call bindBranch()
                            ddlbranch.ClearSelection()
                            If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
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
            ddlbillingcust.DataSource = objbillingcust.GetCitCustomer(True)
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
        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            'Me.ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            Me.ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad
        Private Sub BindStatus()
            Dim objmanu As New BASS.BrinksArya.BusinessLogicLayer.status
            objmanu.OrderBy = " Order by statusname"
            objmanu.WhereClause = " where parentid=45 "
            'ddlstatus.DataSource = objmanu.Getstatus(True)
            ddlstatus.DataSource = objmanu.Getallstatus(True)
            ddlstatus.DataBind()
        End Sub
        Private Overloads Sub BindCitLoc(ByVal ComandName As String)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.Stops
            'Try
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

            Dim GetArrya As ArrayList = Objcit.GetCitLocation(False)
            dgcitloc.DataSource = GetArrya
            dgcitloc.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgcitloc.PageCount, dgcitloc.CurrentPageIndex, GetArrya.Count)
            Objcit.Dispose()
            'Catch ex As Exception
            '    Call TrapError(ex)
            'End Try
        End Sub 'BindCitLoc

        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgcitloc_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcitloc.PageIndexChanged
            dgcitloc.CurrentPageIndex = e.NewPageIndex
            Call BindCitLoc(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgcitloc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcitloc.ItemDataBound
            Dim cmddel As ImageButton            
            Dim ibsort As ImageButton
            Dim hledit, hlTransferStop As HyperLink
            Dim hladd, hlaccess As HyperLink
            Dim citlocid As Integer
            Dim stname As String
            Dim hlattachnumber As HyperLink   '11082016
            Dim lblstopid As Label  '11082016
            Dim lblbilltocustomerid As Label  '11082016
            Dim lblbilltocustomer As Label  '11082016
            Dim lblbranchid As Label '11082016
            Dim lblcustomerid As Label '11082016
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    hladd.ToolTip = ADD_RECORD
                Case ListItemType.Item
                    lblstopid = CType(e.Item.FindControl("lblstopid"), Label) '11082016
                    lblbilltocustomerid = CType(e.Item.FindControl("lblbilltocustomerid"), Label) '11082016
                    lblbilltocustomer = CType(e.Item.FindControl("lblbilltocustomer"), Label) '11082016
                    lblcustomerid = CType(e.Item.FindControl("lblcustomerid"), Label) '11082016
                    lblbranchid = CType(e.Item.FindControl("lblbranchid"), Label) '11082016
                    hlattachnumber = CType(e.Item.FindControl("hlattachnumber"), HyperLink) '11082016
                    hlattachnumber.Attributes.Add("href", "javascript:attachphonenuber('" & lblstopid.Text & "','" & lblbilltocustomerid.Text & "','" & lblbilltocustomer.Text & "','" & lblbranchid.Text & "','" & lblcustomerid.Text & "');")  '11082016
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    citlocid = dgcitloc.DataKeys(e.Item.ItemIndex)

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editstops.aspx?flg=2&id=" & citlocid

                    hlTransferStop = CType(e.Item.FindControl("hlTransferStop"), HyperLink)
                    hlTransferStop.ToolTip = "Transfer Stop"
                    hlTransferStop.NavigateUrl = "editstops.aspx?flg=4&id=" & citlocid

                    hlaccess = CType(e.Item.FindControl("hlaccess"), HyperLink)
                    stname = CType(e.Item.FindControl("Label1"), Label).Text.Trim
                    hlaccess.ToolTip = "Stop Accessories"
                    hlaccess.NavigateUrl = "../StopDtlAccessories/StopDtlAccessoriesList.aspx?Stopid=" & citlocid & "&stopno=" & stname

                Case (ListItemType.AlternatingItem)

                    lblstopid = CType(e.Item.FindControl("lblstopid"), Label) '11082016
                    lblbilltocustomerid = CType(e.Item.FindControl("lblbilltocustomerid"), Label) '11082016
                    lblbilltocustomer = CType(e.Item.FindControl("lblbilltocustomer"), Label) '11082016
                    lblcustomerid = CType(e.Item.FindControl("lblcustomerid"), Label) '11082016
                    lblbranchid = CType(e.Item.FindControl("lblbranchid"), Label) '11082016
                    hlattachnumber = CType(e.Item.FindControl("hlattachnumber"), HyperLink) '11082016

                    hlattachnumber.Attributes.Add("href", "javascript:attachphonenuber('" & lblstopid.Text & "','" & lblbilltocustomerid.Text & "','" & lblbilltocustomer.Text & "','" & lblbranchid.Text & "','" & lblcustomerid.Text & "');")  '11082016
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    citlocid = dgcitloc.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editstops.aspx?flg=2&id=" & citlocid

                    hlTransferStop = CType(e.Item.FindControl("hlTransferStop"), HyperLink)
                    hlTransferStop.ToolTip = "Transfer Stop"
                    hlTransferStop.NavigateUrl = "editstops.aspx?flg=4&id=" & citlocid

                    hlaccess = CType(e.Item.FindControl("hlaccess"), HyperLink)
                    stname = CType(e.Item.FindControl("Label1"), Label).Text.Trim
                    hlaccess.ToolTip = "Stop Accessories"
                    hlaccess.NavigateUrl = "../StopDtlAccessories/StopDtlAccessoriesList.aspx?Stopid=" & citlocid & "&stopno=" & stname
            End Select
        End Sub 'dgcitloc_ItemDataBound

        Public Sub dgcitloc_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcitloc.DeleteCommand
            Dim stopid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            stopid = dgcitloc.DataKeys(e.Item.ItemIndex)
            Dim objcit As New BrinksArya.BusinessLogicLayer.Stops
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                objcit.stopid = stopid
                ExceptionId = objcit.Delete()
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindCitLoc(Nothing) ' Binds the datagrid with remainig record
                    ObjCommon.UpdateStopForXml()
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                objcit.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgcitloc_DeleteCommand


        '' Update On 17-10-2017 ------ Mrunmay
        Public Sub dgcitloc_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcitloc.ItemCommand

            If e.CommandName = "DownloadLOI" Then

                Dim filename As String = CType(e.Item.FindControl("lblFilname"), Label).Text
                Dim filepath As String = CType(e.Item.FindControl("lblFilepath"), Label).Text

                If filename = "" Then

                    ScriptManager.RegisterClientScriptBlock(Me, GetType(Page), UniqueID,
            "javascript:alert('LOI Document not available.')", True)
                    Return

                Else

                    HttpContext.Current.Response.ContentType = "APPLICATION/OCTET-STREAM"
                    Dim Header As [String] = "Attachment; Filename=" + filename
                    HttpContext.Current.Response.AppendHeader("Content-Disposition", Header)
                    Dim Dfile As New System.IO.FileInfo((filepath + filename))
                    HttpContext.Current.Response.WriteFile(Dfile.FullName)
                    HttpContext.Current.Response.[End]()

                End If

            End If

        End Sub
        '' Update On 17-10-2017 ------ Mrunmay


        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCitLoc(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCitLoc(imgbtn.CommandName)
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
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                dgcitloc.CurrentPageIndex = 0
                strQuery.Append(Session("BRANCH_IDS"))

                If Convert.ToInt32(ddlstatename.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid=" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value)) Else strQuery.Append(" and stateid =" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlbillingcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid =" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlcitcustomer.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcitcustomer.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlcityname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cityid=" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value)) Else strQuery.Append(" and cityid =" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value))
                End If

                If Convert.ToInt64(Me.ddlstatus.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE statusid = " & ObjCommon.StringHandler(Me.ddlstatus.SelectedValue)) Else strQuery.Append(" and statusid=" & ObjCommon.StringHandler(Me.ddlstatus.SelectedValue))
                End If

                If ddlbranch.SelectedValue <> 0 Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where branchid = " & ddlbranch.SelectedValue)
                    Else
                        strQuery.Append("and branchid = " & ddlbranch.SelectedValue)
                    End If
                End If

                If txtstopid.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where t1.stopname like '%" & txtstopid.Text & "%'")
                    Else
                        strQuery.Append("and t1.stopname like '%" & txtstopid.Text & "%'")
                    End If
                End If

                If txtstopname.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where stopdesc like '%" & txtstopname.Text & "%'")
                    Else
                        strQuery.Append("and stopdesc like '%" & txtstopname.Text & "%'")
                    End If
                End If
                If txtaccno.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where accountno like '%" & txtaccno.Text & "%'")
                    Else
                        strQuery.Append("and accountno like '%" & txtaccno.Text & "%'")
                    End If
                End If
                If txthrcode.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where hierarchycode like '%" & txthrcode.Text & "%'")
                    Else
                        strQuery.Append("and hierarchycode like '%" & txthrcode.Text & "%'")
                    End If
                End If
                If txtdealercode.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where dealercode like '%" & txtdealercode.Text & "%'")
                    Else
                        strQuery.Append("and dealercode like '%" & txtdealercode.Text & "%'")
                    End If
                End If
                If txtcustcode.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where customerunid like '%" & txtcustcode.Text & "%'")
                    Else
                        strQuery.Append("and customerunid like '%" & txtcustcode.Text & "%'")
                    End If
                End If
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") ''Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindCitLoc(Nothing)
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
        Sub bindstatename()
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
            Objstatename.OrderBy = " Order by statename"
            ddlstatename.DataSource = Objstatename.Getstate(True)
            ddlstatename.DataBind()
            Objstatename.Dispose()
        End Sub
        Sub BindCitLocyname()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
        End Sub
        Private Sub dgcitloc_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcitloc.ItemCreated
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            End If
            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            End If
        End Sub
    End Class
End Namespace
