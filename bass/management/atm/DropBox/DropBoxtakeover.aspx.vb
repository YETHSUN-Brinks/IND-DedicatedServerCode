'*******************************************************************
'Created By     : Anil Morkar
'Created On     : 28/01/2006
'Modified By    : 
'Modified On    : 
'Path           : /management/atmLandmark.aspx
'Version        : 1.0
'Description    : This is a source code file 
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls


Namespace BASS
    Public Class DropBoxTakeover
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        'Protected WithEvents ddlisapproved As DropDownList
        Protected WithEvents txtatmreason As System.Web.UI.WebControls.TextBox
        Private Image As String
        Private Image_Name As String = Nothing
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Private ViewFlag As Boolean
        'Protected WithEvents hlereject As HyperLink
        Protected WithEvents lbPrint As System.Web.UI.WebControls.LinkButton
        Protected WithEvents hdnQuery As System.Web.UI.HtmlControls.HtmlInputHidden
        Protected WithEvents hdnEmailId As System.Web.UI.HtmlControls.HtmlInputHidden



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

            Try
                Master.Page.Title = "DropBox Taken/HandedOver Approval"
                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then

                    txtatmid.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("DropBoxtakeover.aspx")
                    SetPermission(RetValue)


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Me.txtHandedoverDate.Attributes.Add("OnKeyPress", DATE_NUMBER)
                            Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            Me.ddlbank.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(101, Session("GroupId")) 'HotKeylist Display
                            SortOrder = "order by atmnumber"
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right

                            bindbranch()
                            bindbilltocustomer()
                            lblsearch.Text = Session("CASH_BRANCH") & " and cashbranchid = " & Session("branchid")
                            ddlbranch.ClearSelection()
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            bindcustomer()
                            Call BindATM("atmnumber", True)
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../blankpage.aspx")
            End Try


        End Sub
        Public Function getdate(ByVal ddt As Date) As String
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            If ddt.Year = 1900 Then
                Return ""
            Else
                Return objcommon.getBritishFormatDate(ddt)
            End If
        End Function

        Private Overloads Sub BindATM(ByVal ComandName As String, Optional ByVal SchemaOnly As Boolean = False)
            Dim Obj As New BrinksArya.BusinessLogicLayer.AtmDropBox


            '  Try
            'Obj.WhereClause = lblsearch.Text
            Obj.WhereClause = ""
            Obj.atmnumber = txtatmid.Text
            Obj.takeoverdate = ConvertToDateFormat(txtTakenOverDate.Text)
            Obj.handoverdate = ConvertToDateFormat(txtHandedoverDate.Text)
            Obj.keyrecievedate = ConvertToDateFormat(txtKeyRecDate.Text)
            Obj.branchid = ddlbranch.SelectedItem.Value
            Obj.billtocustomerid = ddlbilltocustomer.SelectedItem.Value
            Obj.customerid = ddlbank.SelectedItem.Value
            Obj.statusid = ddlStatus.SelectedItem.Value

            If SchemaOnly = True Then
                Obj.customerid = -1  'this will not fetch any data but only schema
            End If

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Obj.OrderBy = SortOrder & " asc "
                Image = IMAGE_UP
            End If

            Dim GetATMDropBoxDetails As DataSet = Obj.GetATMDropBoxDetails()
            Dim dt As DataTable = GetATMDropBoxDetails.Tables(0)
            dt.DefaultView.Sort = Obj.OrderBy
            dgatm.DataSource = dt
            dgatm.DataBind()
            Obj.Dispose()
            ' Get and Sets the record count and page defenition
            'Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetATMDropBoxDetails.Tables(0).Rows.Count)
            ' Catch ex As Exception
            '    Call TrapError(ex)
            '   End Try
        End Sub

        Protected Sub dgatm_ItemCommand(source As Object, e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.ItemCommand



            If e.CommandName = "handover" Then
                Response.Redirect("editDropBoxtakeover.aspx?flg=2&id=" & e.CommandArgument.ToString() & "&action=handover")

            ElseIf e.CommandName = "approve" Then
                Response.Redirect("editDropBoxtakeover.aspx?flg=2&id=" & e.CommandArgument.ToString() & "&action=approve")

            ElseIf e.CommandName = "reject" Then
                Response.Redirect("editDropBoxtakeover.aspx?flg=2&id=" & e.CommandArgument.ToString() & "&action=reject")

            ElseIf e.CommandName = "edit" Then
                Response.Redirect("editDropBoxtakeover.aspx?flg=2&id=" & e.CommandArgument.ToString() & "&action=edit")

            End If
        End Sub


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindATM(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
            Dim ibsort As ImageButton
            Dim atmdbid As Integer

            Dim hladd As HyperLink
            Dim isreject, itemcol, Altcol As String
            Dim hdnlbllocid As Label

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

                    atmdbid = dgatm.DataKeys(e.Item.ItemIndex)

                    isreject = CType(e.Item.FindControl("isreject"), Label).Text

                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)

                    If isreject = 1 Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        itemcol = "#33ffff"
                    Else
                        itemcol = "White"
                    End If

                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & itemcol.Trim & "';")

                    DoDataBound(e)

                Case (ListItemType.AlternatingItem)

                    atmdbid = dgatm.DataKeys(e.Item.ItemIndex)
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)

                    isreject = CType(e.Item.FindControl("isreject"), Label).Text
                    If isreject = 1 Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        Altcol = "#33ffff"
                    Else
                        Altcol = "#eeeeee"
                    End If
                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & Altcol.Trim & "';")

                    DoDataBound(e)

            End Select

            If e.Item.FindControl("btnEdit") IsNot Nothing Then
                Dim btnEdit As ImageButton = CType(e.Item.FindControl("btnEdit"), ImageButton)

                If ViewState("isEditAllowed") = 0 And btnEdit IsNot Nothing Then
                    btnEdit.Visible = False
                End If

            End If

            If e.Item.FindControl("btnHandOver") IsNot Nothing Then
                Dim btnHandOver As ImageButton = CType(e.Item.FindControl("btnHandOver"), ImageButton)

                If ViewState("isHandOverAllowed") = 0 And btnHandOver IsNot Nothing Then
                    btnHandOver.Visible = False
                End If
            End If

            If e.Item.FindControl("btnApprove") IsNot Nothing And e.Item.FindControl("btnReject") IsNot Nothing Then
                Dim btnApprove As ImageButton = CType(e.Item.FindControl("btnApprove"), ImageButton)
                Dim btnReject As ImageButton = CType(e.Item.FindControl("btnReject"), ImageButton)

                Dim lblstatusid As Label = CType(e.Item.FindControl("lblstatusid"), Label)

                If lblstatusid.Text = "3" Then 'takeover requested
                    If ViewState("isTakeOverApproveAllowed") > 0 Then
                        btnApprove.Visible = True
                    Else
                        btnApprove.Visible = False
                    End If

                    If ViewState("isTakeOverRejectAllowed") > 0 Then
                        btnReject.Visible = True
                    Else
                        btnReject.Visible = False
                    End If

                ElseIf lblstatusid.Text = "4" Then  ' handover request
                    If ViewState("isHandOverApproveAllowed") > 0 Then
                        btnApprove.Visible = True
                    Else
                        btnApprove.Visible = False
                    End If

                    If ViewState("isHandOverRejectAllowed") > 0 Then
                        btnReject.Visible = True
                    Else
                        btnReject.Visible = False
                    End If

                End If

            End If

        End Sub 'dgatm_ItemDataBound.

        Private Sub DoDataBound(ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs)

            Dim btnEdit As ImageButton = CType(e.Item.FindControl("btnEdit"), ImageButton)
            Dim btnHandOver As ImageButton = CType(e.Item.FindControl("btnHandOver"), ImageButton)
            Dim btnApprove As ImageButton = CType(e.Item.FindControl("btnApprove"), ImageButton)
            Dim btnReject As ImageButton = CType(e.Item.FindControl("btnReject"), ImageButton)
            Dim lblstatusid As Label = CType(e.Item.FindControl("lblstatusid"), Label)
            Dim lblstatus As Label = CType(e.Item.FindControl("lblstatus"), Label)

            If lblstatusid IsNot Nothing Then
                If lblstatusid.Text = "2" Then 'Active
                    btnEdit.Visible = True
                    btnHandOver.Visible = True
                    btnApprove.Visible = False
                    btnReject.Visible = False
                    lblstatus.Text = "Active"
                ElseIf lblstatusid.Text = "10" Then 'InActive
                    btnEdit.Visible = False
                    btnHandOver.Visible = False
                    btnApprove.Visible = False
                    btnReject.Visible = False
                    lblstatus.Text = "InActive"
                ElseIf lblstatusid.Text = "3" Then  'TakeOver Approval Request
                    btnEdit.Visible = True
                    btnHandOver.Visible = False
                    btnApprove.Visible = True
                    btnReject.Visible = True
                    lblstatus.Text = "TakeOver Request"
                ElseIf lblstatusid.Text = "4" Then  'HandOver approval Request
                    btnEdit.Visible = False
                    btnHandOver.Visible = False
                    btnApprove.Visible = True
                    btnReject.Visible = True
                    lblstatus.Text = "HandOver Request"
                ElseIf lblstatusid.Text = "9" Then  'Rejected
                    btnEdit.Visible = False
                    btnHandOver.Visible = False
                    btnApprove.Visible = False
                    btnReject.Visible = False
                    lblstatus.Text = "Rejected"
                End If
            End If
        End Sub

        'Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
        '    Dim imgbtn As ImageButton = CType(sender, ImageButton)
        '    Image_Name = imgbtn.CommandArgument
        '    Call BindATM(imgbtn.CommandName)
        'End Sub

        Public Function CheckApprove(ByVal isreject As Integer) As Boolean
            If Session("IsApproveAllowed") = 1 Then
                If isreject = 0 Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If

        End Function
        Public Function CheckReject(ByVal isreject As Integer) As Boolean
            'If Session("IsRejectAllowed") = 1 Then
            If isreject = 1 Then
                Return True
            Else
                Return False
            End If
            'Else
            ' Return False
            ' End If

        End Function
        Public Function VisibleReject(ByVal isreject As Integer) As Boolean
            If Session("IsRejectAllowed") = 1 Then
                If isreject = 0 Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        End Function

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindATM(imgbtn.CommandName)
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
                dgatm.CurrentPageIndex = 0
                'strQuery.Append(Session("CASH_BRANCH"))

                'If Convert.ToInt32(ddlbank.SelectedItem.Value) > 0 Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlbank.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlbank.SelectedItem.Value))

                'End If

                '' Search on Location
                'If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then

                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))

                'End If

                'If Not txtatmid.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & ObjCommon.StringHandler(txtatmid.Text) & "%'") Else strQuery.Append(" and atmnumber like '%" & ObjCommon.StringHandler(Me.txtatmid.Text) & "%'")
                'End If

                'If Not txtHandedoverDate.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE handedoverdate = '" & ObjCommon.GetUSFormatDate(txtHandedoverDate.Text) & "'") Else strQuery.Append(" and handedoverdate  = '" & ObjCommon.GetUSFormatDate(Me.txtHandedoverDate.Text) & "'")
                'End If

                'If Not txtTakenOverDate.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE takeoverdate = '" & ObjCommon.GetUSFormatDate(txtTakenOverDate.Text) & "'") Else strQuery.Append(" and takeoverdate  = '" & ObjCommon.GetUSFormatDate(Me.txtTakenOverDate.Text) & "'")
                'End If

                'If Not txtKeyRecDate.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE keyRecieveDate = '" & ObjCommon.GetUSFormatDate(txtKeyRecDate.Text) & "'") Else strQuery.Append(" and keyRecieveDate  = '" & ObjCommon.GetUSFormatDate(Me.txtKeyRecDate.Text) & "'")
                'End If

                'lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                If dgatm.CurrentPageIndex > 0 Then dgatm.CurrentPageIndex = 0
                Call BindATM(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally

                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Sub bindcustomer()
            Dim Objbank As New BASS.BrinksArya.BusinessLogicLayer.Customer
            Objbank.OrderBy = " Order by customername"
            Objbank.WhereClause = "where customerid in (select bankid from T_atm)"
            ddlbank.DataSource = Objbank.GetCustomer(True)
            ddlbank.DataBind()
            Objbank.Dispose()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub bindbilltocustomer()
            Dim Objbank As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objbank.OrderBy = " Order by billtocustomer"
            ddlbilltocustomer.DataSource = Objbank.GetAtmBillToCustomer(True)
            ddlbilltocustomer.DataBind()
            ddlbilltocustomer.Dispose()
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            GlobelFunction.SetGridColour(e)

        End Sub

        Private Function ConvertToDateFormat(ByVal value As String) As String
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            If value.Trim <> "" Then
                Return ObjCommon.GetUSFormatDate(value)
            Else
                Return value
            End If

        End Function

        Private Sub SetPermission(ByVal RetVal As Integer)
            If RetVal > 0 Then
                ViewState("isNewTakeOverAllowed") = (RetVal And 2) / 2
                ViewState("isHandOverAllowed") = (RetVal And 134217728) / 134217728

                ViewState("isTakeOverApproveAllowed") = (RetVal And 8388608) / 8388608
                ViewState("isHandOverApproveAllowed") = (RetVal And 16777216) / 16777216
                ViewState("isTakeOverRejectAllowed") = (RetVal And 33554432) / 33554432
                ViewState("isHandOverRejectAllowed") = (RetVal And 67108864) / 67108864

                ViewState("isEditAllowed") = (RetVal And 4) / 4


            End If
        End Sub


    End Class

End Namespace
