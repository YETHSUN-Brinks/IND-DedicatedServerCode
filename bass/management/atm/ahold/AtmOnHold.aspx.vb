Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls


Namespace BASS

    'Public Class AtmOnHold
    Public Class AtmOnHold

        Inherits System.Web.UI.Page

        'Protected WithEvents ddlisapproved As DropDownList
        ' Protected WithEvents Txtreason As TextBox
        Private imgpath As String
        Private imagebtn As String ' = "ibBranchid"
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents lbDepartmentid As LinkButton
        Private Image As String
        Private Image_Name As String '= Nothing
        Private ViewFlag As Boolean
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
            Dim RetValue As Integer
            Master.Page.Title = "Temporary Suspend/Hold"
            Try
                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then

                    Me.Txtatm.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmonhold.aspx")


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ' Me.ddlisapproved.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.Ddlcustomername.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'Session("IsApproveAllowed") = (RetValue And 16) / 16
                            'Session("IsRejectAllowed") = (RetValue And 32) / 32


                            'If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                            '    Me.hledit.Visible = False
                            '    Me.cmddel.Visible = False
                            'End If

                            'If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                            '    Session("IsEditAllowed") = 0
                            '    Session("IsDeleteAllowed") = 0
                            'End If
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(201, Session("GroupId"))
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            Call bindbranch()
                            ddlbranch.ClearSelection()

                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If

                            'lblsearch.Text = session("BRANCH_IDS")
                            Call bindcustomername(Me.ddlbranch.SelectedItem.Value)
                            'Call bindatm()
                            Call BindAtmOnHold("AtmNumber")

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
            Return objcommon.getBritishFormatDate(ddt)
        End Function
        Private Overloads Sub BindAtmOnHold(ByVal ComandName As String)
            Dim objatmonhold As New BrinksArya.BusinessLogicLayer.atmOnHold
            '  Try
            objatmonhold.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objatmonhold.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objatmonhold.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = objatmonhold.Get_atmOnhold
            Dgatm.DataSource = GetVeh
            Dgatm.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Dgatm.PageCount, Dgatm.CurrentPageIndex, GetVeh.Count)
            ' Catch ex As Exception
            '    Call TrapError(ex)
            '   End Try
        End Sub 'bindBindAtmOnHold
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
            ' If Session("IsRejectAllowed") = 1 Then
            If isreject = 1 Then
                Return True
            Else
                Return False
            End If
            '  Else
            'Return False
            ' End If

        End Function
        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd, hlview As HyperLink
            Dim hlereject As HyperLink
            Dim isreject, itemcol, Altcol As String
            Dim atmdetailid As Integer
            Dim hdnlbllocid As Label
            'Try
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
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)
                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
                    hlview.Attributes.Add("href", "javascript:viewatm(" & hdnlbllocid.Text.Trim & ");")

                    'atmonholdid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    atmdetailid = dgatm.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = APPROVE_RECORD
                    hledit.NavigateUrl = "editatmonhold.aspx?flg=2&id=" & atmdetailid
                    'hlereject = CType(e.Item.FindControl("hlereject"), HyperLink)
                    'hlereject.ToolTip = "Rejected"
                    isreject = CType(e.Item.FindControl("isreject"), Label).Text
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
                    atmdetailid = dgatm.DataKeys(e.Item.ItemIndex)
                    'atmonholdid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = APPROVE_RECORD
                    hledit.NavigateUrl = "editatmonhold.aspx?flg=2&id=" & atmdetailid
                    'hlereject = CType(e.Item.FindControl("hlereject"), HyperLink)
                    'hlereject.ToolTip = "Rejected"
                    isreject = CType(e.Item.FindControl("isreject"), Label).Text
                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)
                    'hlview.Attributes.Add("onclick", "return viewatm(" & hdnlbllocid.Text.Trim & ");")
                    hlview.Attributes.Add("href", "javascript:viewatm(" & hdnlbllocid.Text.Trim & ");")

                    If isreject = 1 Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        Altcol = "#33ffff"
                    Else
                        Altcol = "#eeeeee"
                    End If
                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & Altcol.Trim & "';")

            End Select
            'Catch ex As Exception
            '   Call TrapError(ex)
            '  End Try
        End Sub 'dgatm_ItemDataBound
        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.DeleteCommand
            Dim atmdetailid As Integer
            'atmonholdid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            atmdetailid = dgatm.DataKeys(e.Item.ItemIndex)
            Dim obj As New BrinksArya.BusinessLogicLayer.atmOnHold
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                obj.atmdetailid = atmdetailid
                ExceptionId = obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindAtmOnHold(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
               
                obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatm_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmOnHold(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmOnHold(imgbtn.CommandName)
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
                dgatm.CurrentPageIndex = 0
                strQuery.Append(Session("BRANCH_IDS"))
                ' Search on Location
                If Not Me.txtonholddate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE onholddate ='" & ObjCommon.GetUSFormatDate(Me.txtonholddate.Text) & "'") Else strQuery.Append(" and onholddate = '" & ObjCommon.GetUSFormatDate(Me.txtonholddate.Text) & "'")
                End If


                ' Search on Location
                If ddlbranch.SelectedItem.Value.ToString <> "" And ddlbranch.SelectedItem.Value.ToString <> "0" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If

                If Ddlcustomername.SelectedItem.Value.ToString <> "" And Ddlcustomername.SelectedItem.Value.ToString <> "0" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(Ddlcustomername.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(Ddlcustomername.SelectedItem.Value))
                End If
                If Not Me.Txtatm.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & ObjCommon.StringHandler(Me.Txtatm.Text) & "%'") Else strQuery.Append(" and atmnumber like '%" & ObjCommon.StringHandler(Me.Txtatm.Text) & "%'")
                End If
                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindAtmOnHold(Nothing)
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
