Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls


Namespace BASS

    'Public Class AtmOnResume
    Public Class AtmOnResume

        Inherits System.Web.UI.Page

        Private imgpath As String
        Private imagebtn As String ' = "ibBranchid"

        Private Image As String
        Private Image_Name As String '= Nothing
        Private ViewFlag As Boolean
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Protected WithEvents lbPrint As System.Web.UI.WebControls.LinkButton
        Protected WithEvents hdnQuery As System.Web.UI.HtmlControls.HtmlInputHidden
        Protected WithEvents hdnEmailId As System.Web.UI.HtmlControls.HtmlInputHidden
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents lbDepartmentid As LinkButton
        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Dim RetValue As Integer
            Master.Page.Title = "Resume Approval"
            Try

                If Not Page.IsPostBack Then

                    Me.Txtatm.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmonresume.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        'Me.Ddlisapproved.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.Ddlcustomername.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        If (RetValue And 1) / 1 Then
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'Session("IsApproveAllowed") = (RetValue And 16) / 16
                            'Session("IsRejectAllowed") = (RetValue And 32) / 32

                            'If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                            '    Me.hledit.Visible = False
                            'End If
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(301, Session("GroupId"))
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = Session("CASH_BRANCH") & " and branchid = " & Session("branchid")
                            Call bindbranch()
                            ddlbranch.ClearSelection()

                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If

                            lblsearch.Text = Session("BRANCH_IDS")
                            Call bindcustomername(Me.ddlbranch.SelectedItem.Value)
                            'Call bindatm()
                            Call BindAtmOnresume("AtmNumber")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If (ViewFlag) Then Server.Transfer("../../../blankpage.aspx")
            End Try
        End Sub
        Public Function getdate(ByVal ddt As Date) As String
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Return objcommon.getBritishFormatDate(ddt)
        End Function
        Private Overloads Sub BindAtmOnresume(ByVal ComandName As String)
            Dim objatmonresume As New BrinksArya.BusinessLogicLayer.atmonresume
            ' Try
            objatmonresume.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objatmonresume.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objatmonresume.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetVeh As ArrayList = objatmonresume.Get_atmonresume
            Dgatm.DataSource = GetVeh
            Dgatm.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Dgatm.PageCount, Dgatm.CurrentPageIndex, GetVeh.Count)
            'Catch ex As Exception
            '   Call TrapError(ex)
            '  End Try
        End Sub 'bindBindAtmOnresume
        Public Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
            
        End Sub
        'Public Sub bindcustomername()
        '    Try
        '        Dim Objcustomername As New BASS.BrinksArya.BusinessLogicLayer.Customer
        '        Ddlcustomername.DataSource = Objcustomername.GetCustomer(True)
        '        Ddlcustomername.DataBind()
        '        Objcustomername.Dispose()
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    End Try
        'End Sub

        Public Sub bindcustomername(ByVal branchid As Integer)
            Dim objbank As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.OrderBy = " Order by customername"
            objbank.WhereClause = " where branchid= " & branchid
            Ddlcustomername.DataSource = objbank.GetBranchCustomer(True)
            Ddlcustomername.DataBind()
            objbank.Dispose()
        End Sub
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
            ' Else
            ' Return False
            ' End If

        End Function
        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles Dgatm.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd, hlview As HyperLink
            Dim hlereject As HyperLink
            Dim atmdetailid As Integer
            Dim isreject, itemcol, Altcol As String
            Dim hdnlbllocid As Label
            ' Try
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
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    'atmonresumeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    atmdetailid = dgatm.DataKeys(e.Item.ItemIndex)
                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)
                    'hlview.Attributes.Add("onclick", "return viewatm(" & hdnlbllocid.Text.Trim & ");")
                    hlview.Attributes.Add("href", "javascript:viewatm(" & hdnlbllocid.Text.Trim & ");")

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'hledit.ToolTip = EDIT_RECORD
                    hledit.ToolTip = APPROVE_RECORD
                    hledit.NavigateUrl = "editatmonresume.aspx?flg=2&id=" & atmdetailid
                    isreject = CType(e.Item.FindControl("isreject"), Label).Text
                    'hlereject = CType(e.Item.FindControl("hlereject"), HyperLink)
                    'hlereject.ToolTip = "Rejected"
                    If isreject = 1 Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        itemcol = "#33ffff"
                    Else
                        itemcol = "White"
                    End If

                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & itemcol.Trim & "';")


                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    atmdetailid = Dgatm.DataKeys(e.Item.ItemIndex)
                    'atmonresumeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'hledit.ToolTip = EDIT_RECORD
                    hledit.ToolTip = APPROVE_RECORD
                    hledit.NavigateUrl = "editatmonresume.aspx?flg=2&id=" & atmdetailid
                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)
                    'hlview.Attributes.Add("onclick", "return viewatm(" & hdnlbllocid.Text.Trim & ");")
                    hlview.Attributes.Add("href", "javascript:viewatm(" & hdnlbllocid.Text.Trim & ");")

                    isreject = CType(e.Item.FindControl("isreject"), Label).Text
                    If isreject = 1 Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        Altcol = "#33ffff"
                    Else
                        Altcol = "#eeeeee"
                    End If
                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & Altcol.Trim & "';")


                    'hlereject = CType(e.Item.FindControl("hlereject"), HyperLink)
                    'hlereject.ToolTip = "Rejected"
            End Select
            'Catch ex As Exception
            '   Call TrapError(ex)
            '  End Try
        End Sub 'dgatm_ItemDataBound
        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles Dgatm.DeleteCommand
            Dim atmdetailid As Integer
            'atmonresumeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            atmdetailid = Dgatm.DataKeys(e.Item.ItemIndex)
            Dim objatmonresume As New BrinksArya.BusinessLogicLayer.atmonresume
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                objatmonresume.atmdetailid = atmdetailid
                ExceptionId = objatmonresume.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindAtmOnresume(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Dim obj As New BrinksArya.BusinessLogicLayer.Common
                obj.UpdateXml()
                obj.Dispose()
                objatmonresume.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatm_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmOnresume(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmOnresume(imgbtn.CommandName)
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

                strQuery.Append(Session("BRANCH_IDS"))
                dgatm.CurrentPageIndex = 0
                If Not Me.txtonresumedate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE onresumedate = '" & ObjCommon.StringHandler(Me.txtonresumedate.Text) & "'") Else strQuery.Append(" and onresumedate = '" & ObjCommon.StringHandler(Me.txtonresumedate.Text) & "'")
                End If
                ' Search on Location
                If Not Convert.ToInt32(ddlbranch.SelectedValue) = 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                    'Else
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE techcompanyid in (" & Session("techcompanyid") & ")") Else strQuery.Append(" and branchid in (" & Session("techcompanyid") & ")")
                End If

                If Not Convert.ToInt32(Ddlcustomername.SelectedValue) = 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(Ddlcustomername.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(Ddlcustomername.SelectedItem.Value))
                    'Else
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE techcompanyid in (" & Session("techcompanyid") & ")") Else strQuery.Append(" and branchid in (" & Session("techcompanyid") & ")")
                End If
                If Not Me.Txtatm.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & ObjCommon.StringHandler(Me.Txtatm.Text) & "%'") Else strQuery.Append(" and atmnumber like '%" & ObjCommon.StringHandler(Me.Txtatm.Text) & "%'")
                End If
                'If Not Me.Txtreason.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE  reason like '%" & ObjCommon.StringHandler(Me.Txtreason.Text) & "%'") Else strQuery.Append(" and  reason like '%" & ObjCommon.StringHandler(Me.Txtreason.Text) & "%'")
                'End If
                'If Not Ddlisapproved.SelectedItem.Value.ToString = "--Select--" Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE isapproved= '" & Ddlisapproved.SelectedItem.Value.ToString & "'") Else strQuery.Append(" and isapproved= '" & Ddlisapproved.SelectedItem.Value.ToString & "'")
                'End If
                ' Bind the data grid with filtered records
                lblsearch.Text = strQuery.ToString
                Call BindAtmOnresume(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub Dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call bindcustomername(Me.ddlbranch.SelectedItem.Value)
        End Sub
    End Class

End Namespace
