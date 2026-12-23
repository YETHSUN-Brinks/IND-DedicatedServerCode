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
    Public Class atmHandednover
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
                Master.Page.Title = "HandedOver Approval"
                'lblsearch.Text = session("BRANCH_IDS")
                If Not Page.IsPostBack Then

                    txtatmid.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atmhandedover.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Me.txtHandedoverDate.Attributes.Add("OnKeyPress", DATE_NUMBER)
                            Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            Me.ddlbank.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            lblhotkey.Text = GlobelFunction.HotkeylistAll(101, Session("GroupId")) 'HotKeylist Display
                            SortOrder = "order by atmnumber"
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                           
                            bindbranch()
                            lblsearch.Text = Session("CASH_BRANCH") & " and cashbranchid = " & Session("branchid")
                            ddlbranch.ClearSelection()
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            bindcustomer()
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
       
        Private Overloads Sub BindATM(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmHandedOver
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

            Dim GetAtmHandedOver As ArrayList = Obj.Get_atmHandedOver
            dgatm.DataSource = GetAtmHandedOver
            dgatm.DataBind()
            Obj.Dispose()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetAtmHandedOver.Count)
            ' Catch ex As Exception
            '    Call TrapError(ex)
            '   End Try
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
            Dim hledit As HyperLink

            Dim hlereject As HyperLink
            Dim atmdetailid As Integer

            Dim hladd, hlview, hlreject As HyperLink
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
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    atmdetailid = dgatm.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = APPROVE_RECORD
                    hledit.NavigateUrl = "editatmhandedover.aspx?flg=2&id=" & atmdetailid
                    'hlereject = CType(e.Item.FindControl("hlereject"), HyperLink)
                    'hlereject.ToolTip = "Rejected"
                    isreject = CType(e.Item.FindControl("isreject"), Label).Text
                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlreject = CType(e.Item.FindControl("hlreject"), HyperLink)
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)
                    ' hlview.Attributes.Add("href", " viewatm(" & hdnlbllocid.Text.Trim & ");")
                    hlview.ToolTip = "View Atm Information"
                    hlview.Attributes.Add("href", "javascript:viewatm(" & hdnlbllocid.Text.Trim & ");")

                    hlreject.ToolTip = "Reject Atm"
                    hlreject.Attributes.Add("href", "javascript:GetUrl('../atmrej/rejectatm.aspx?flg=3&id=" & atmdetailid & "&amp;statusid=3&amp;hidpath=../../atm/ato/atmtakenover.aspx&amp;su=')")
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
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = APPROVE_RECORD
                    hledit.NavigateUrl = "editatmhandedover.aspx?flg=2&id=" & atmdetailid
                    'hlereject = CType(e.Item.FindControl("hlereject"), HyperLink)
                    'hlereject.ToolTip = "Rejected"

                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlreject = CType(e.Item.FindControl("hlreject"), HyperLink)
                    hdnlbllocid = CType(e.Item.FindControl("hdnlbllocid"), Label)

                    hlview.ToolTip = "View Atm Information"
                    'hlview.Attributes.Add("onclick", "return viewatm(" & hdnlbllocid.Text.Trim & ");")
                    hlview.Attributes.Add("href", "javascript:viewatm(" & hdnlbllocid.Text.Trim & ");")

                    hlreject.ToolTip = "Reject Atm"
                    ' hlreject.Attributes.Add("onclick", "GetUrl('../atmrej/atmrej.aspx?flg=3&id=" & atmdetailid & "&amp;statusid=3&amp;hidpath=../../atm/ato/atmtakenover.aspx&amp;su=')")
                    hlreject.Attributes.Add("href", "javascript:GetUrl('../atmrej/rejectatm.aspx?flg=3&id=" & atmdetailid & "&amp;statusid=3&amp;hidpath=../../atm/ato/atmtakenover.aspx&amp;su=')")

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

        End Sub 'dgatm_ItemDataBound.
        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.DeleteCommand
            Dim atmdetailid As Integer

            atmdetailid = dgatm.DataKeys(e.Item.ItemIndex)
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmTakenOver
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Obj.atmdetailid = atmdetailid
                ExceptionId = Obj.Delete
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
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatm_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindATM(imgbtn.CommandName)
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
                strQuery.Append(Session("CASH_BRANCH"))
                
                If Convert.ToInt32(ddlbank.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlbank.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlbank.SelectedItem.Value))
                    
                End If

                ' Search on Location
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then

                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cashbranchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and cashbranchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))

                End If

                If Not txtatmid.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & ObjCommon.StringHandler(txtatmid.Text) & "%'") Else strQuery.Append(" and atmnumber like '%" & ObjCommon.StringHandler(Me.txtatmid.Text) & "%'")
                End If

                If Not txtHandedoverDate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE handedoverdate = '" & ObjCommon.GetUSFormatDate(txtHandedoverDate.Text) & "'") Else strQuery.Append(" and handedoverdate  = '" & ObjCommon.GetUSFormatDate(Me.txtHandedoverDate.Text) & "'")
                End If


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
            Objbank.OrderBy = " Order by customername"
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
          
        End Sub
    End Class

End Namespace
