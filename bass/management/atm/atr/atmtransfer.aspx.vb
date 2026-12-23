Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS

Namespace BASS
    'Public Class atmtransfer
    Public Class atmtransfer
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents lbDepartmentid As LinkButton
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Protected WithEvents hlimg As ImageButton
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
            Master.Page.Title = "Transfer History"
            Try
                'lblsearch.Text = Session("CASH_BRANCH")
                If Not Page.IsPostBack Then

                    Me.txtatmid.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmtransfer.aspx")


                 
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'Session("IsApproveAllowed") = (RetValue And 16) / 16
                            'Session("IsRejectAllowed") = (RetValue And 32) / 32

                            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            SortOrder = "order by oldatmnumber"
                            dgatmtrans.CurrentPageIndex = 0
                            dgatmtrans.PagerStyle.Mode = PagerMode.NumericPages
                            dgatmtrans.PageSize = PAGE_SIZE
                            dgatmtrans.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(101, Session("GroupId"))
                            lblsearch.Text = Session("CASH_BRANCH") & " and cashbranchid = " & Session("branchid")
                            Call bindbranch()

                            ddlbranch.ClearSelection()

                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If

                            Call BindATM("frombranchname")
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
        Public Function getDate(ByVal dt As Date) As String
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Return objcommon.getBritishFormatDate(dt)
        End Function
        Public Function getTakeoverImg(ByVal objisrej As Integer, ByVal objisapp As Integer) As Boolean
            If Session("IsTransferTakeoverAllowed") Then
                If objisrej = 0 Then
                    If objisapp = 1 Then
                        Return True
                    Else
                        Return False
                    End If
                Else
                    Return False
                End If
            Else
                Return False
            End If
        End Function
        Public Function getDeleteImg(ByVal objisrej As Integer, ByVal objisapp As Integer) As Boolean
            'If Session("IsDeleteAllowed") Then
            '    If Session("IsTransferTakeoverAllowed") = 0 Then
            '        If objisrej = 0 Then
            '            If objisapp = 1 Then
            '                Return True
            '            Else
            '                Return False
            '            End If
            '        Else
            '            Return False
            '        End If
            '    Else
            '        Return False
            '    End If
            'Else
            '    Return False
            'End If
            If Session("IsDeleteAllowed") Then
                If getTakeoverImg(objisrej, objisapp) = True Then
                    Return False
                Else
                    Return True
                End If
            Else
                Return False
            End If
        End Function
        Public Function CheckApprove(ByVal isreject As Integer, ByVal objisapp As Integer) As Boolean
            If Session("IsApproveAllowed") = 1 Then
                If isreject = 0 Then
                    If objisapp = 1 Then
                        Return False
                    Else
                        Return True
                    End If
                Else
                    Return False
                End If
            Else
                Return False
            End If
        End Function
        Public Function CheckReject(ByVal isreject As Integer) As Boolean
            If isreject = 1 Then
                Return True
            Else
                Return False
            End If
        End Function
        Public Sub CheckImg(ByVal isapprove As Integer)
            If isapprove = 0 Then
                hlimg.Visible = False
            Else
                hlimg.Visible = True
            End If
        End Sub

        Private Overloads Sub BindATM(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.AtmTransfer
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

            Dim GetVeh As ArrayList = Obj.Get_AtmTransfer
            dgatmtrans.DataSource = GetVeh
            dgatmtrans.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatmtrans.PageCount, dgatmtrans.CurrentPageIndex, GetVeh.Count)
        End Sub 'BindATM
        Sub bindbranch()

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = session("BRANCH_IDS")
            Dim GetVeh As ArrayList = Obj.Getbranch(True)
            ddlbranch.DataSource = GetVeh
            ddltobranch.DataSource = GetVeh
            ddltobranch.DataBind()
            ddlbranch.DataBind()


        End Sub

        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatmtrans_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatmtrans.PageIndexChanged
            dgatmtrans.CurrentPageIndex = e.NewPageIndex
            Call BindATM(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatmtrans_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmtrans.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hlereject, hlview As HyperLink
            Dim hladd, hltakeover As HyperLink
            Dim atmid, tobid, oaid As Integer
            Dim hdnlbllocid As Label
            Dim newano, isreject, itemcol, Altcol As String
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

                    tobid = CType(e.Item.FindControl("hdntobid"), Label).Text
                    atmid = dgatmtrans.DataKeys(e.Item.ItemIndex)
                    newano = CType(e.Item.FindControl("hdnnewano"), Label).Text
                    oaid = CType(e.Item.FindControl("hdnoaid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = APPROVE_RECORD
                    hledit.NavigateUrl = "editatmtransfer.aspx?flg=2&id=" & atmid
                    hltakeover = CType(e.Item.FindControl("hltakeover"), HyperLink)
                    hltakeover.ToolTip = "TakeOver"
                    hltakeover.NavigateUrl = "../../atm/atm/editatm.aspx?flg=4&id=" & oaid & "&tobid=" & tobid & "&newano=" & newano & "&oaid=" & oaid & "&atmtrid=" & atmid
                    'hlereject = CType(e.Item.FindControl("hlereject"), HyperLink)
                    'hlereject.ToolTip = "Rejected"
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)
                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
                    hlview.Attributes.Add("href", "javascript:viewatm(" & hdnlbllocid.Text.Trim & ");")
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
                    atmid = dgatmtrans.DataKeys(e.Item.ItemIndex)
                    tobid = CType(e.Item.FindControl("hdntobid"), Label).Text
                    newano = CType(e.Item.FindControl("hdnnewano"), Label).Text
                    oaid = CType(e.Item.FindControl("hdnoaid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = APPROVE_RECORD
                    hledit.NavigateUrl = "editatmtransfer.aspx?flg=2&id=" & atmid
                    hltakeover = CType(e.Item.FindControl("hltakeover"), HyperLink)
                    hltakeover.ToolTip = "TakeOver"
                    hltakeover.NavigateUrl = "../../atm/atm/editatm.aspx?flg=4&id=" & oaid & "&tobid=" & tobid & "&newano=" & newano & "&oaid=" & oaid & "&atmtrid=" & atmid
                    'hlereject = CType(e.Item.FindControl("hlereject"), HyperLink)
                    'hlereject.ToolTip = "Rejected"
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)
                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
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


            End Select
        End Sub 'dgatmtrans_ItemDataBound
        Public Sub dgatmtrans_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatmtrans.DeleteCommand
            Dim atmid As Integer

            atmid = dgatmtrans.DataKeys(e.Item.ItemIndex)
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmTakenOver
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.atmdetailid = atmid
                ExceptionId = Obj.DeleteTR
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindATM(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                Dim obj1 As New BrinksArya.BusinessLogicLayer.Common
                obj1.UpdateXml()
                obj1.Dispose()

                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatmtrans_DeleteCommand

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

            'Try

            dgatmtrans.CurrentPageIndex = 0
            strQuery.Append(Session("CASH_BRANCH"))
            If Not txtatmid.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE oldatmnumber like '%" & ObjCommon.StringHandler(txtatmid.Text) & "%'") Else strQuery.Append(" and oldatmnumber like '%" & ObjCommon.StringHandler(Me.txtatmid.Text) & "%'")
            End If

            ' Search on Location
            If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE cashbranchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and cashbranchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
            End If
            If Convert.ToInt32(ddltobranch.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE tobranchid=" & ObjCommon.StringHandler(ddltobranch.SelectedItem.Value)) Else strQuery.Append(" and tobranchid =" & ObjCommon.StringHandler(ddltobranch.SelectedItem.Value))
            End If

            lblsearch.Text = strQuery.ToString
            ' Bind the data grid with filtered records
            Call BindATM(Nothing)
            'Catch er As Exception
            '   TrapError(er)
            ' Finally
            ObjCommon.Dispose()
            'End Try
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

        Private Sub dgatmtrans_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatmtrans.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
    End Class

End Namespace
