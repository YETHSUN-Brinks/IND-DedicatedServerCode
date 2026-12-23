Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Public Class atmrej
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Protected WithEvents txthandedOverdate As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlbank As DropDownList
        'Protected WithEvents ddlisapproved As DropDownList
        Protected WithEvents txtatmreason As System.Web.UI.WebControls.TextBox
        Private Image As String
        Private Image_Name As String = Nothing
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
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
            'Put user code to initialize the page here
            Dim RetValue As Integer

            Try
                If Not Page.IsPostBack Then
                    Me.Master.Page.Title = "Atm Reject"
                    Me.txtatmid.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmrej.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            ' Me.ddlbank.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(101, Session("GroupId")) 'HotKeylist Display
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            lblsearch.Text = Session("CASH_BRANCH") & " and cashbranchid = " & Session("branchid")

                            SortOrder = "order by atmnumber"
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            'Call BindBranch()
                            bindbranch()
                            ddlbranch.ClearSelection()
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            ' bindcustomer()
                            Call BindATM("atmnumber")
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
        'Private Function imgDisabled()
        '    hledit.Visible = False
        '    cmddel.Visible = False
        'End Function
        Private Overloads Sub BindATM(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.AtmRejected
            '  Try
            Obj.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetAtmRej As ArrayList = Obj.GetAtmRejected()
            dgatm.DataSource = GetAtmRej
            dgatm.DataBind()
            Obj.Dispose()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetAtmRej.Count)
            '  Catch ex As Exception
            '     Call TrapError(ex)
            '    End Try
        End Sub 'BindATM


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindATM(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            
            Try
                Select Case e.Item.ItemType
                    Case ListItemType.Header
                        If Not Image_Name Is Nothing Then
                            ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                            ibsort.ImageUrl = ".." & Image
                            ibsort.Visible = True
                        End If

                    Case ListItemType.Item
                        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")

                    Case (ListItemType.AlternatingItem)
                        cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                        cmddel.Attributes.Add("onclick", "return getconfirm();")
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgatm_ItemDataBound
        Public Function GetUrl(ByVal id As String, ByVal status As String) As String
            Dim url As String
            Dim pagePath As String = Page.Request.RawUrl.ToString
            Select Case status
                Case 3
                    url = "../ato/editatmtakenover.aspx?flg=3&id=" & id & "&su=" & pagePath
                Case 4
                    url = "../aho/editatmhandedover.aspx?flg=3&id=" & id & "&su=" & pagePath
                Case 5
                    url = "../atr/editatmtransfer.aspx?flg=3&id=" & id & "&su=" & pagePath
                Case 6
                    url = "../ahold/editatmonhold.aspx?flg=3&id=" & id & "&su=" & pagePath
                Case 7
                    url = "../aresume/editatmonresume.aspx?flg=3&id=" & id & "&su=" & pagePath
            End Select
            Return url
        End Function
        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.DeleteCommand
            Dim atmdetailid As Integer

            atmdetailid = dgatm.DataKeys(e.Item.ItemIndex)
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmTakenOver
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim statusid As Label
            Dim ErrMsg As String = ""
            statusid = dgatm.Items(e.Item.ItemIndex).FindControl("lblstatusid")
            Try

                Obj.atmdetailid = atmdetailid
                If statusid.Text.Trim = "5" Then
                    ExceptionId = Obj.DeleteTRRejAtm
                Else
                    ExceptionId = Obj.DeleteRejAtm
                End If
                ObjCommon.UpdateXml()
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    ' Binds the datagrid with remainig record
                End If

            Catch er As Exception
                Call TrapError(er)
            Finally

                Obj.Dispose()
                ObjCommon.Dispose()
                Call BindATM(Nothing)
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatm_DeleteCommand
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindATM(imgbtn.CommandName)
        End Sub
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
                strQuery.Append(Session("CASH_BRANCH"))
                ' Search on bank
                'If Convert.ToInt32(ddlbank.SelectedItem.Value) > 0 Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlbank.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlbank.SelectedItem.Value))
                '    ' Else
                '    ' If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
                'End If

                ' Search on Location
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    'If strQuery.Length = 0 Then strQuery.Append(" WHERE flmbranchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and flmbranchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cashbranchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and cashbranchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))

                End If

                If Not txtatmid.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & ObjCommon.StringHandler(txtatmid.Text) & "%'") Else strQuery.Append(" and atmnumber like '%" & ObjCommon.StringHandler(Me.txtatmid.Text) & "%'")
                End If

                'If Not txthandedOverdate.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE handedoverdate = '" & ObjCommon.StringHandler(txthandedOverdate.Text) & "'") Else strQuery.Append(" and handedoverdate  = '" & ObjCommon.StringHandler(Me.txthandedOverdate.Text) & "'")
                'End If

                'If Not txtatmreason.Text.Trim.Equals("") Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE reason like '%" & ObjCommon.StringHandler(Me.txtatmreason.Text) & "%'") Else strQuery.Append(" and reason like '%" & ObjCommon.StringHandler(Me.txtatmreason.Text) & "%'")
                'End If

                'If Not ddlisapproved.SelectedItem.Value.ToString = "--Select--" Then
                '    If strQuery.Length = 0 Then strQuery.Append(" WHERE isapproved= '" & ddlisapproved.SelectedItem.Value.ToString & "'") Else strQuery.Append(" and isapproved= '" & ddlisapproved.SelectedItem.Value.ToString & "'")
                'End If

                lblsearch.Text = strQuery.ToString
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
            ddlbank.DataSource = Objbank.GetCustomer(True)
            ddlbank.DataBind()
            Objbank.Dispose()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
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
        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            GlobelFunction.SetGridColour(e)
            'If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
            '    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
            '    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            'End If
            'If e.Item.ItemType = ListItemType.AlternatingItem Then
            '    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
            '    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            'End If
        End Sub
    End Class
End Namespace
