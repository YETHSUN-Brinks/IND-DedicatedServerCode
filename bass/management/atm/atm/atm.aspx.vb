Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Web.Services
Namespace BASS
    Public Class atm
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents lbDepartmentid As LinkButton
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Public nm1 As String
        'Protected WithEvents lbPrint As System.Web.UI.WebControls.LinkButton
        'Protected WithEvents hdnQuery As System.Web.UI.HtmlControls.HtmlInputHidden
        'Protected WithEvents hdnEmailId As System.Web.UI.HtmlControls.HtmlInputHidden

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
            Dim RetValue As Long
            Master.Page.Title = "Machine Details"
            txtatmid.Focus()

            Try
                'lblsearch.Text = session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                If Not Page.IsPostBack Then
                    'txtAF.Text = "00:01"
                    'txtAT.Text = "23:59"

                    'Response.Buffer = True
                    'Response.ExpiresAbsolute = Now().Subtract(New TimeSpan(1, 0, 0, 0))
                    'Response.Expires = 0
                    'Response.CacheControl = "no-cache"
                    fillDrp()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("atm.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            'ddlbank.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            'ddlstatus.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            SortOrder = "order by atmnumber"
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            '27112015
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call bindbranch()
                            ddlbranch.ClearSelection()
                            'If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranch.Items.FindByValue(0).Selected = True
                            'End If
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            bindbank(Session("branchid"))
                            BindStatus()

                            BindStopType()

                            BindATM("atmnumber")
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
        Sub BindStatus()
            Dim objstatus As New BASS.BrinksArya.BusinessLogicLayer.status
            objstatus.OrderBy = " Order by statusname"
            objstatus.WhereClause = " where parentid=1"
            ddlstatus.DataSource = objstatus.Getstatus(True)
            ddlstatus.DataBind()
            objstatus.Dispose()
        End Sub


        Sub bindstoptype()
            Dim objtype As New BASS.BrinksArya.BusinessLogicLayer.StopType
            objtype.OrderBy = " Order by stoptypename"
            ddlStopType.DataSource = objtype.GetStopType(True)
            ddlStopType.DataBind()
        End Sub


        Sub bindbank(ByVal branchid As Integer)
            'Dim Objbank As New BASS.BrinksArya.BusinessLogicLayer.Customer
            Dim objbank As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            'ddlbank.DataSource = Objbank.GetCustomer(True)
            objbank.OrderBy = " Order by customername"
            objbank.WhereClause = " where branchid =" & branchid
            ddlbank.DataSource = objbank.GetBranchCustomer(True)
            ddlbank.DataBind()
            objbank.Dispose()
        End Sub
        Private Overloads Sub BindATM(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Atm

            'Obj.WhereClause = lblsearch.Text & " and statusid in (2,3) "
            If lblsearch.Text.Equals("") Then
                Obj.WhereClause = Session("BRANCH_IDS")
            Else
                Obj.WhereClause = lblsearch.Text
            End If
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetAtm As ArrayList = Obj.GetAtmLW

            dgatm.DataSource = GetAtm
            dgatm.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetAtm.Count)

            Obj.Dispose()

        End Sub 'BindATM
        Sub bindbranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.OrderBy = " Order by branchname"
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True)
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub

        Protected Sub dgatm_ItemCommand(source As Object, e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.ItemCommand
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.AtmRestricationTimeCollection
            If e.CommandName = "Plus" Then
                ' pnlpopup.Visible = True
                Dim lblatmid As Label
                lblatmid = CType(e.Item.FindControl("lblatmid"), Label)
                lblAtmNumber.Text = lblatmid.Text  ' dgatm.DataKeys(e.Item.ItemIndex)

                objatm.WhereClause = " where atmnumber=" & "'" & lblAtmNumber.Text & "'"

                itm = objatm.AtmRestricationTime()

                txtAF.Text = itm(0).availableFrom
                txtAT.Text = itm(0).availableTo
                If itm(0).open24x7 = 1 Then
                    rdbtnOpen.SelectedIndex = 0

                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "CheckVisibilityvb()", True)
                Else
                    rdbtnOpen.SelectedIndex = 1
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "CheckVisibilityvb1()", True)

                End If

                If itm(0).AMPMFrom = "AM" Then
                    drptime.SelectedIndex = 0
                ElseIf itm(0).AMPMFrom = "PM" Then
                    drptime.SelectedIndex = 1
                Else

                End If
                If itm(0).AMPMTo = "AM" Then
                    drpTime2.SelectedIndex = 0
                ElseIf itm(0).AMPMTo = "PM" Then
                    drpTime2.SelectedIndex = 1
                Else

                End If



                BindRejectReason()

                'If itm(0).rejectedreasonid = 80 Then
                '    DDLAccessReason.SelectedIndex = 1
                'ElseIf itm(0).rejectedreasonid = 81 Then
                '    DDLAccessReason.SelectedIndex = 2
                'Else
                '    DDLAccessReason.SelectedIndex = 0
                'End If

                DDLAccessReason.Items.FindByValue(itm(0).rejectedreasonid).Selected = True
                ' ClientScript.RegisterStartupScript(Me.GetType(), "alert", "CheckDiv();", True)
                'ScriptManager.RegisterStartupScript(Me, Page.GetType, "Script", "CheckDiv();", True)
                'DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Left, hdnleft.Value)
                'DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Top, hdntop.Value)
                DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "Block")
                'DivId.Visible = True
                'Me.ModalPopupExtender1.Show()
            End If

        End Sub
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "None")
            Call BindATM(Nothing)
        End Sub 'dgtm_PageIndexChanged
        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit, hllock As HyperLink
            Dim hladd As HyperLink
            Dim atmid, statusid As Integer
            Dim lblatmid As Label
            Dim hlaccess, hlview As HyperLink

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

                    atmid = dgatm.DataKeys(e.Item.ItemIndex)

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'manish code
                    hlaccess = CType(e.Item.FindControl("hlaccess"), HyperLink)

                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editatm.aspx?flg=2&id=" & atmid

                    lblatmid = CType(e.Item.FindControl("lblatmid"), Label)

                    hllock = CType(e.Item.FindControl("hllock"), HyperLink)
                    hllock.ToolTip = "Atm Lock Information"
                    hllock.NavigateUrl = "editatmlock.aspx?flg=2&id=" & atmid & "&atmno=" & lblatmid.Text.Trim

                    'manish 
                    hlaccess.NavigateUrl = "../AtmDtlAccessories/AtmDtlAccessoriesList.aspx?atmid=" & atmid & "&atmno=" & lblatmid.Text.Trim

                    statusid = CType(e.Item.FindControl("lblstatusid"), Label).Text.Trim

                    If statusid = 4 Or statusid = 5 Or statusid = 6 Or statusid = 7 Or statusid = 8 Or statusid = 9 Or statusid = 10 Then
                        hledit.Visible = False
                        hllock.Visible = False
                        hlaccess.Visible = False
                    Else
                        'Edit
                        If Session("IsEditAllowed") Then
                            hledit.Visible = True
                        Else
                            hledit.Visible = False
                        End If

                        ' Atm Lock Information
                        If Session("IsAtmLockInformationAllowed") Then
                            hllock.Visible = True
                        Else
                            hllock.Visible = False
                        End If

                        ' Atm Accessories
                        If Session("IsAtmAccessoriesAllowed") Then
                            hlaccess.Visible = True
                        Else
                            hlaccess.Visible = False
                        End If
                    End If

                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
                    hlview.Attributes.Add("href", "javascript:viewatm(" & atmid & ");")


                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    atmid = dgatm.DataKeys(e.Item.ItemIndex)

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editatm.aspx?flg=2&id=" & atmid

                    'manish code 
                    hlaccess = CType(e.Item.FindControl("hlaccess"), HyperLink)


                    lblatmid = CType(e.Item.FindControl("lblatmid"), Label)

                    hllock = CType(e.Item.FindControl("hllock"), HyperLink)
                    hllock.ToolTip = "Atm Lock Information"
                    hllock.NavigateUrl = "editatmlock.aspx?flg=2&id=" & atmid & "&atmno=" & lblatmid.Text.Trim
                    'manish 
                    hlaccess.NavigateUrl = "../AtmDtlAccessories/AtmDtlAccessoriesList.aspx?atmid=" & atmid & "&atmno=" & lblatmid.Text.Trim

                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
                    hlview.Attributes.Add("href", "javascript:viewatm(" & atmid & ");")

                    statusid = CType(e.Item.FindControl("lblstatusid"), Label).Text.Trim

                    If statusid = 4 Or statusid = 5 Or statusid = 6 Or statusid = 7 Or statusid = 8 Or statusid = 9 Or statusid = 10 Then
                        hledit.Visible = False
                        hllock.Visible = False
                        hlaccess.Visible = False
                    Else
                        'Edit
                        If Session("IsEditAllowed") Then
                            hledit.Visible = True
                        Else
                            hledit.Visible = False
                        End If

                        ' Atm Lock Information
                        If Session("IsAtmLockInformationAllowed") Then
                            hllock.Visible = True
                        Else
                            hllock.Visible = False
                        End If

                        ' Atm Accessories
                        If Session("IsAtmAccessoriesAllowed") Then
                            hlaccess.Visible = True
                        Else
                            hlaccess.Visible = False
                        End If
                    End If


                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Atm Information"
                    hlview.Attributes.Add("href", "javascript:viewatm(" & atmid & ");")


            End Select
        End Sub 'dgatm_ItemDataBound
        Sub BindRejectReason()
            Dim objreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objreason.OrderBy = " Order by rejectedreasonid"
            objreason.WhereClause = "where parentid=" & ConfigurationManager.AppSettings("accessreasonid")
            DDLAccessReason.DataSource = objreason.Get_atmrejectedreason(True)
            DDLAccessReason.DataBind()
        End Sub
        Protected Sub ServerVal2(ByVal source As Object, ByVal args As ServerValidateEventArgs)

            Dim avFrTime As DateTime = "01/01/1900" + " " + txtAF.Text
            Dim avToTime As DateTime = "01/01/1900" + " " + txtAT.Text
            If (txtAF.Text <> "") Then


                Dim totFromMin As DateTime = Convert.ToDateTime(txtAF.Text)
                Dim timeFrom = totFromMin.Hour * 60 + totFromMin.Minute




                If (drptime.SelectedValue = 1 And timeFrom > 720) Then
                    args.IsValid = False


                    'Else
                    '    avFrTime = "01/01/1900" + " " + txtAF.Text + "PM"
                    '    'dt = dt.ToString("dd/mm/yyyy HH:MM")

                End If
            End If


        End Sub
        Protected Sub ServerVal3(ByVal source As Object, ByVal args As ServerValidateEventArgs)

            Dim avFrTime As DateTime = "01/01/1900" + " " + txtAF.Text
            Dim avToTime As DateTime = "01/01/1900" + " " + txtAT.Text

            If (txtAT.Text <> "") Then
                Dim totToMin As DateTime = Convert.ToDateTime(txtAT.Text)
                Dim timeTo = totToMin.Hour * 60 + totToMin.Minute




                If (drpTime2.SelectedValue = 1 And timeTo > 720) Then
                    'avToTime = "01/01/1900" + " " + txtAT.Text + "AM"
                    args.IsValid = False
                    'Else
                    '    avToTime = "01/01/1900" + " " + txtAT.Text + "PM"
                    '    'dt = dt.ToString("dd/mm/yyyy HH:MM")

                End If


            End If

        End Sub
        Private Sub fillDrp()
            drptime.Items.Add(New ListItem("AM", 1))
            drptime.Items.Add(New ListItem("PM", 2))

            drpTime2.Items.Add(New ListItem("AM", 1))
            drpTime2.Items.Add(New ListItem("PM", 2))
        End Sub
        Protected Sub imgbtn_Click(ByVal sender As Object, ByVal e As ImageClickEventArgs)

            'lblAtmNumber.Text = dgatm.DataKeys(e.Item.ItemIndex)
            'txtAF.Text = ""
            'txtAT.Text = ""
            'rdbtnOpen.ClearSelection()
            'drptime.ClearSelection()
            'drpTime2.ClearSelection()
            'fillDrp()
            'BindRejectReason()
            'Me.ModalPopupExtender1.Show()


        End Sub

        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.DeleteCommand
            Dim atmid As Integer
            atmid = dgatm.DataKeys(e.Item.ItemIndex)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Atm
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "None")
                Obj.atmid = atmid
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindATM(Nothing) ' Binds the datagrid with remainig record
                    ObjCommon.UpdateAtmForXml()
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Dim objc As New BrinksArya.BusinessLogicLayer.Common
                objc.UpdateXml()
                objc.Dispose()
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgatm_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "None")
            Image_Name = imgbtn.CommandArgument
            Call BindATM(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)

            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "None")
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
                If Convert.ToInt32(ddlbank.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlbank.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlbank.SelectedItem.Value))
                    ' Else
                    ' If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
                End If

                If Not txtatmid.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & ObjCommon.StringHandler(txtatmid.Text) & "%'") Else strQuery.Append(" and atmnumber like '%" & ObjCommon.StringHandler(Me.txtatmid.Text) & "%'")
                End If
                If Not txtCustAtmid.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE custatmnumber like '%" & ObjCommon.StringHandler(txtCustAtmid.Text) & "%'") Else strQuery.Append(" and custatmnumber like '%" & ObjCommon.StringHandler(Me.txtCustAtmid.Text) & "%'")
                End If
                ' Search on Location
                'onvert.ToInt32(ddlbranch.SelectedItem.Value) > 0
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE flmbranchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and flmbranchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If

                If Convert.ToInt32(ddlstatus.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE statusid=" & ddlstatus.SelectedItem.Value) Else strQuery.Append(" and statusid =" & ddlstatus.SelectedItem.Value)
                End If

                If Convert.ToInt32(ddlStopType.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stoptypeid=" & ddlStopType.SelectedItem.Value) Else strQuery.Append(" and stoptypeid =" & ddlStopType.SelectedItem.Value)
                End If

                If ddlSlaType.SelectedItem.Value <> "0" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE slacode='" & ObjCommon.StringHandler(ddlSlaType.SelectedItem.Value) & "'") Else strQuery.Append(" and slacode ='" & ObjCommon.StringHandler(ddlSlaType.SelectedItem.Value) & "'")
                End If

                If Convert.ToInt32(ddldropboxpickup.SelectedItem.Value) <> 2 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE DBCheque=" & ddldropboxpickup.SelectedItem.Value) Else strQuery.Append(" and DBCheque =" & ddldropboxpickup.SelectedItem.Value)
                End If




                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "None")
                Call BindATM(Nothing)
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
            Server.Transfer("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        'Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
        '    If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
        '        e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='#ffff33';this.style.cursor='hand'")
        '        e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
        '        Dim atmid As Integer
        '        atmid = dgatm.DataKeys(e.Item.ItemIndex)
        '        e.Item.Attributes.Add("onclick", "javascript:window.open('editatm.aspx?flg=2&id=" & atmid & "');")
        '    End If

        '    If e.Item.ItemType = ListItemType.AlternatingItem Then
        '        e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='#ffff33';this.style.cursor='hand'")
        '        e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
        '        Dim atmid As Integer
        '        atmid = dgatm.DataKeys(e.Item.ItemIndex)
        '        e.Item.Attributes.Add("onclick", "javascript:window.open('editatm.aspx?flg=2&id=" & atmid & "');")
        '    End If
        'End Sub

        'Private Sub dgatm_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgatm.SelectedIndexChanged
        '    dgatm.SelectedItem.Attributes.Item("onmouseover") = "this.style.cursor='hand'"
        '    dgatm.SelectedItem.Attributes.Remove("onmouseout")
        '    ' Label1.Text = "You selected :" & dgatm.SelectedItem.Cells(0).Text & " " & dgatm.SelectedItem.Cells(1).Text
        'End Sub
        'If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
        '     e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='#ffff33';this.style.cursor='hand'")
        '     e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
        '     e.Item.Attributes.Add("onclick", "javascript:__doPostBack('" & "DataGrid1:" & "_ctl" & (e.Item.ItemIndex + 2) & ":_ctl0','')")
        ' End If

        ' If e.Item.ItemType = ListItemType.AlternatingItem Then
        '     e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='#ffff33';this.style.cursor='hand'")
        '     e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
        '     e.Item.Attributes.Add("onclick", "javascript:__doPostBack('" & "DataGrid1:" & "_ctl" & (e.Item.ItemIndex + 2) & ":_ctl0','')")
        ' End If

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "None")
            Call bindbank(ddlbranch.SelectedItem.Value)
        End Sub

        Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload

        End Sub

        'Protected Sub btn1_click(sender As Object, e As System.EventArgs) Handles Button1.Click
        '    ScriptManager.RegisterStartupScript(Me, [GetType](), "alert", "alert('fsdf')", True)
        '    Me.ModalPopupExtender1.Show()
        'End Sub

        <WebMethod()>
        Public Shared Function Check(ByVal nm As String) As String
            Dim Obj As New BrinksArya.BusinessLogicLayer.Atm
            Dim nm1() As String
            nm1 = nm.Split("^")
            Dim rdbopen As Integer
            Dim AF As String
            Dim AT As String
            Dim ampmfrom As String
            Dim ampmto As String
            Dim reason As Integer
            Dim atmnumber1 As String
            Dim ret As Integer
            rdbopen = CInt(nm1(0))
            AF = nm1(1)
            AT = nm1(2)
            reason = CInt(nm1(3))
            atmnumber1 = nm1(4)
            ampmfrom = nm1(5)
            ampmto = nm1(6)


            Obj.atmnumber = atmnumber1
            Obj.open24x7 = rdbopen
            If rdbopen = 0 Then
                If ampmfrom = 1 Then
                    Obj.AvailableFrom = "01/01/1900" + " " + AF + "AM"
                Else
                    Obj.AvailableFrom = "01/01/1900" + " " + AF + "PM"
                End If
                If ampmto = 1 Then
                    Obj.AvailableTo = "01/01/1900" + " " + AT + "AM"
                Else
                    Obj.AvailableTo = "01/01/1900" + " " + AT + "PM"
                End If
                Obj.AccessReasonId = reason
            Else

                Obj.AvailableFrom = ""
                Obj.AvailableTo = ""
                Obj.AccessReasonId = 0
            End If


            ret = Obj.Update_T_atm()
            If ret = 0 Then
                Return "Record Saved Successfully" '+ rdbopen.ToString() + Convert.ToString(AF) + Convert.ToString(AT) + reason.ToString() + atmnumber1 + ""
            End If

            Return "Please Check Error "
        End Function

        'Protected Sub rdbtnOpen_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles rdbtnOpen.SelectedIndexChanged
        '    If rdbtnOpen.SelectedValue = "1" Then
        '        registrationtimeid.Visible = False
        '    Else
        '        registrationtimeid.Visible = True
        '    End If
        '    Me.ModalPopupExtender1.Show()
        'End Sub

        'Protected Sub Cancel_Click(sender As Object, e As System.EventArgs) Handles btnCancel.Click
        '    'DivId.Visible = False
        '    DivId.Attributes.CssStyle.Add(HtmlTextWriterStyle.Display, "None")
        'End Sub



    End Class

End Namespace
