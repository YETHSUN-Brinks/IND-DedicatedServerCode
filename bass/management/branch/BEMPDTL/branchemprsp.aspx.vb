'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/15/2005
'Modified By    : Tejaswini 
'Modified On    : 10/28/2005
'Path           : /masters/branchemployees.aspx
'Version        : 1.0
'Description    : This is a source code file of UI branchemployees.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient


Namespace BASS



    Public Class branchemprsp
        Inherits System.Web.UI.Page
        Protected WithEvents lbsearch As System.Web.UI.WebControls.LinkButton
        Protected WithEvents txtdepartmentid As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtlname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtcode As System.Web.UI.WebControls.TextBox
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Protected WithEvents ibDepartmentid As ImageButton
        Protected WithEvents DataGrid1 As DataGrid
        Protected WithEvents lbDepartmentid As LinkButton
        Private Image As String
        Private Image_Name As String = Nothing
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

            Master.Page.Title = "RSp/NickName Allocation'"
            Try
                If Not Page.IsPostBack Then
                    txtempcode.Focus()


                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("branchemprsp.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            '  SortOrder = "order by branchemployeesname"
                            dgemprsp.CurrentPageIndex = 0
                            dgemprsp.PagerStyle.Mode = PagerMode.NumericPages
                            dgemprsp.PageSize = PAGE_SIZE
                            dgemprsp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call bindbranch()
                            ddlbranch.ClearSelection()

                            If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid =" & Session("branchid")
                            Call Bindbranchemployees("fname")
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

        End Sub 'Page_Load
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Private Overloads Sub Bindbranchemployees(ByVal ComandName As String)
            Dim Objbemprsp As New BASS.BrinksArya.BusinessLogicLayer.EmpDtl

            Objbemprsp.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objbemprsp.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objbemprsp.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            'Dim GetVeh As ArrayList = Objbemprsp.GetV_EmpDetail(False)
            Dim GetVeh As ArrayList = Objbemprsp.GetV_EmpDetailnew(False)

            dgemprsp.DataSource = GetVeh
            dgemprsp.DataBind()

            Dim GetVeh1 As DataTable = Getexportdata(lblsearch.Text)

            dgalldata.DataSource = GetVeh1
            dgalldata.DataBind()
            If GetVeh.Count > 0 Then
                btnexport.Visible = True
            Else
                btnexport.Visible = False
            End If

            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgemprsp.PageCount, dgemprsp.CurrentPageIndex, GetVeh.Count)

            Objbemprsp.Dispose()

        End Sub 'Bindbranchemployees



         Public Function Getexportdata(ByVal strtring As String) As DataTable
            Dim str As String = "Select employeetype,branchname,employeecode,fname,mname,lname,statusname,personalno,nickname,case when ismhlock=1 then 'YES' Else '' end  [MH Key Assign],rsp1 as [MH RSP],case when issnglock=1 then 'YES' else '' end [SNG Key Assign],isnull(snglockno,'') as [SNG RSP],case when manual=1 then 'YES' else '' end [Manual Key Assign],isnull(manuallockno,'')as [FIXED RSP],isnull(question,'') as question,isnull(answer,'')as answer,isnull(remarks,'') as remarks,case when isbackupkey=1 then 'YES' else '' end [isbackupkey],tkid as [SNG TK ID],tkidmh as [MH TK ID] from V_EmpDetailnew" & strtring
            'Dim str As String = "Select employeeid,employeetypeid,employeetype,branchid,branchcode,branchname,employeecode,fname,mname,lname,statusid,statusname,personalno,nickname,ismhlock,rsp1,rsp2,issnglock,isnull(snglockno,'')as snglockno,manual=1,isnull(manuallockno,'')as manuallockno,isnull(question,'') as question,isnull(answer,'')as answer,isnull(remarks,'') as remarks,empdetlid,isbackupkey,tkid,tkidmh,isnull(istkidmh,'') as istkidmh, isnull(istkidsng,'') as istkidsng from V_EmpDetailnew " & strtring
            Dim dr As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, str)
            Dim dt As DataTable = New DataTable()
            dt.Load(dr)
            Return dt
        End Function


        '********************************************************************
        'dgbranchemploees_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgbranch_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgemprsp.PageIndexChanged
            dgemprsp.CurrentPageIndex = e.NewPageIndex
            Call Bindbranchemployees(Nothing)
        End Sub 'dgemprsp_PageIndexChanged
        Private Sub dgbranch_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgemprsp.ItemDataBound

            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim employeedtlid, branchid As Integer
            Dim bkey As Boolean
            Dim MHlock As Boolean
            Dim SNGlock As Boolean
            Dim FIXEDlock As Boolean
	    Dim PERTOlock As Boolean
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
                    employeedtlid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    branchid = CType(e.Item.FindControl("lblbranchid"), Label).Text.Trim

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editbranchemprsp.aspx?flg=2&id=" & employeedtlid & "&branchid=" & branchid

                    bkey = CType(e.Item.FindControl("lblbackupkey"), Label).Text
                    If bkey Then
                        e.Item.FindControl("imgappbackupkey").Visible = True
                        e.Item.FindControl("imgregbackupkey").Visible = False
                    Else
                        e.Item.FindControl("imgappbackupkey").Visible = False
                        e.Item.FindControl("imgregbackupkey").Visible = True
                    End If


                    MHlock = CType(e.Item.FindControl("lblismhlock"), Label).Text
                    If MHlock Then
                        Dim chk As CheckBox = e.Item.FindControl("chkmhlock1")
                        chk.Checked = True
                        chk.Enabled = False
                    Else
                        Dim chk As CheckBox = e.Item.FindControl("chkmhlock1")
                        chk.Checked = False
                        chk.Enabled = False
                    End If

                    SNGlock = CType(e.Item.FindControl("lblissnglock"), Label).Text
                    If SNGlock Then
                        Dim chk As CheckBox = e.Item.FindControl("chksnglock1")
                        chk.Checked = True
                        chk.Enabled = False
                    Else
                        Dim chk As CheckBox = e.Item.FindControl("chksnglock1")
                        chk.Checked = False
                        chk.Enabled = False
                    End If

                    FIXEDlock = CType(e.Item.FindControl("lblmanual"), Label).Text
                    If FIXEDlock Then
                        Dim chk As CheckBox = e.Item.FindControl("chkmanuallock1")
                        chk.Checked = True
                        chk.Enabled = False
                    Else
                        Dim chk As CheckBox = e.Item.FindControl("chkmanuallock1")
                        chk.Checked = False
                        chk.Enabled = False
                    End If

		    PERTOlock = CType(e.Item.FindControl("lblperto"), Label).Text
                    If PERTOlock Then
                        Dim chk As CheckBox = e.Item.FindControl("chkpertolock")
                        chk.Checked = True
                        chk.Enabled = False
                    Else
                        Dim chk As CheckBox = e.Item.FindControl("chkpertolock")
                        chk.Checked = False
                        chk.Enabled = False
                    End If


                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    employeedtlid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    branchid = CType(e.Item.FindControl("lblbranchid"), Label).Text.Trim

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editbranchemprsp.aspx?flg=2&id=" & employeedtlid & "&branchid=" & branchid
                    bkey = CType(e.Item.FindControl("lblbackupkey"), Label).Text
                    If bkey Then
                        e.Item.FindControl("imgappbackupkey").Visible = True
                        e.Item.FindControl("imgregbackupkey").Visible = False
                    Else
                        e.Item.FindControl("imgappbackupkey").Visible = False
                        e.Item.FindControl("imgregbackupkey").Visible = True
                    End If

                    MHlock = CType(e.Item.FindControl("lblismhlock"), Label).Text
                    If MHlock Then
                        Dim chk As CheckBox = e.Item.FindControl("chkmhlock1")
                        chk.Checked = True
                        chk.Enabled = False
                    Else
                        Dim chk As CheckBox = e.Item.FindControl("chkmhlock1")
                        chk.Checked = False
                        chk.Enabled = False
                    End If

                    SNGlock = CType(e.Item.FindControl("lblissnglock"), Label).Text
                    If SNGlock Then
                        Dim chk As CheckBox = e.Item.FindControl("chksnglock1")
                        chk.Checked = True
                        chk.Enabled = False
                    Else
                        Dim chk As CheckBox = e.Item.FindControl("chksnglock1")
                        chk.Checked = False
                        chk.Enabled = False
                    End If

                    FIXEDlock = CType(e.Item.FindControl("lblmanual"), Label).Text
                    If FIXEDlock Then
                        Dim chk As CheckBox = e.Item.FindControl("chkmanuallock1")
                        chk.Checked = True
                        chk.Enabled = False
                    Else
                        Dim chk As CheckBox = e.Item.FindControl("chkmanuallock1")
                        chk.Checked = False
                        chk.Enabled = False
                    End If
		
  		    
                    PERTOlock = CType(e.Item.FindControl("lblperto"), Label).Text
                    If PERTOlock Then
                        Dim chk As CheckBox = e.Item.FindControl("chkpertolock")
                        chk.Checked = True
                        chk.Enabled = False
                    Else
                        Dim chk As CheckBox = e.Item.FindControl("chkpertolock")
                        chk.Checked = False
                        chk.Enabled = False
                    End If

            End Select
            
        End Sub

        '*******************************************************************************************************
        'dgemprsp_DeleteCommand() soubroutine delete the selected record
        '********************************************************************************************************
        Public Sub dgbranch_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgemprsp.DeleteCommand
            Dim employeeid As Integer
            'employeeid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            employeeid = dgemprsp.DataKeys(e.Item.ItemIndex)
            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.EmpDtl
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                'Get the Department id of the record to be deleted
                Objbranchemployees.empdetlid = employeeid
                ExceptionId = Objbranchemployees.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call Bindbranchemployees(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Objbranchemployees.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgemprsp_DeleteCommand
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindbranchemployees(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call Bindbranchemployees(imgbtn.CommandName)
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
                dgemprsp.CurrentPageIndex = 0
                strQuery.Append(Session("BRANCH_IDS"))
                If Not txtempcode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE employeecode like '%" & ObjCommon.StringHandler(txtempcode.Text.Trim) & "%'") Else strQuery.Append(" and employeecode like '%" & ObjCommon.StringHandler(txtempcode.Text.Trim) & "%'")
                End If
                If Not txtfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE fname like '%" & ObjCommon.StringHandler(txtfname.Text.Trim) & "%'") Else strQuery.Append(" and fname like '%" & ObjCommon.StringHandler(txtfname.Text.Trim) & "%'")
                End If
                If Not txtmh.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE  rsp1 like '%" & ObjCommon.StringHandler(txtmh.Text.Trim) & "%'") Else strQuery.Append(" and rsp1 like '%" & ObjCommon.StringHandler(txtmh.Text.Trim) & "%'")
                End If
                If Not txtsng.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE  snglockno like '%" & ObjCommon.StringHandler(txtsng.Text.Trim) & "%'") Else strQuery.Append(" and snglockno like '%" & ObjCommon.StringHandler(txtsng.Text.Trim) & "%'")
                End If
                If Not txtmanual.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE  manuallockno like '%" & ObjCommon.StringHandler(txtmanual.Text.Trim) & "%'") Else strQuery.Append(" and manuallockno like '%" & ObjCommon.StringHandler(txtmanual.Text.Trim) & "%'")
                End If
                If Not txtnick.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE  nickname like '%" & ObjCommon.StringHandler(txtnick.Text.Trim) & "%'") Else strQuery.Append(" and nickname like '%" & ObjCommon.StringHandler(txtnick.Text.Trim) & "%'")
                End If
                ' Search on Location
                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                    'Else
                    ' If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid in (" & Session("branchids") & ")") Else strQuery.Append(" and branchid in (" & Session("branchids") & ")")
                End If
                If chkmh.Checked = True Then
                    Dim mhquery As Integer = 1
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE ismhlock=" & ObjCommon.StringHandler(mhquery)) Else strQuery.Append(" and ismhlock =" & ObjCommon.StringHandler(mhquery))
                    'Else
                    '    Dim mhquery As Integer = 0
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE ismhlock=" & ObjCommon.StringHandler(mhquery)) Else strQuery.Append(" and ismhlock =" & ObjCommon.StringHandler(mhquery))
                End If
                If chksng.Checked = True Then
                    Dim sngquery As Integer = 1
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE issnglock=" & ObjCommon.StringHandler(sngquery)) Else strQuery.Append(" and issnglock =" & ObjCommon.StringHandler(sngquery))
                    'Else
                    '    Dim sngquery As Integer = 0
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE issnglock=" & ObjCommon.StringHandler(sngquery)) Else strQuery.Append(" and issnglock =" & ObjCommon.StringHandler(sngquery))
                End If
                If chkmanual.Checked = True Then
                    Dim manualquery As Integer = 1
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE manual=" & ObjCommon.StringHandler(manualquery)) Else strQuery.Append(" and manual =" & ObjCommon.StringHandler(manualquery))
                    'Else
                    '    Dim manualquery As Integer = 0
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE manual=" & ObjCommon.StringHandler(manualquery)) Else strQuery.Append(" and manual =" & ObjCommon.StringHandler(manualquery))
                End If
		 If chkperto.Checked = True Then
                    Dim manualquery As Integer = 1
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE ispertolock=" & ObjCommon.StringHandler(manualquery)) Else strQuery.Append(" and ispertolock =" & ObjCommon.StringHandler(manualquery))
                    'Else
                    '    Dim manualquery As Integer = 0
                    '    If strQuery.Length = 0 Then strQuery.Append(" WHERE manual=" & ObjCommon.StringHandler(manualquery)) Else strQuery.Append(" and manual =" & ObjCommon.StringHandler(manualquery))
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call Bindbranchemployees(Nothing)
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

        Private Sub dgemprsp_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgemprsp.ItemCreated
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            End If
            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            End If
        End Sub
         Private Sub EXCEL()
            Response.Clear()
            Response.Buffer = True
            'Response.ContentType = "application/pdf"
            Response.ContentType = "application/vnd.ms-excel"
            Response.Charset = ""
            Me.EnableViewState = False
            Dim oStringWriter As New System.IO.StringWriter()
            Dim oHtmlTextWriter As New System.Web.UI.HtmlTextWriter(oStringWriter)
            'Page.ClearControls(myDataGrid)
            ' dgalldata.RenderControl(oHtmlTextWriter)
            dgalldata.RenderControl(oHtmlTextWriter)
            'myDataGrid.RenderControl(oHtmlTextWriter)
            Response.Write(oStringWriter.ToString())
            Response.[End]()

        End Sub
        Protected Sub btnexport_Click(sender As Object, e As System.EventArgs) Handles btnexport.Click
            Call EXCEL()
        End Sub
    End Class

End Namespace
