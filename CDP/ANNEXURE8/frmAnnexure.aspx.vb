Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class frmAnnexure

        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "Stop Feasibility "

            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("StopEntry.aspx") 'This function returns value based on rights assigned to that Page'
                    Me.txtfromdate.Text = objcommon.getBritishFormatDate(Now)
                    Me.txttodate.Text = objcommon.getBritishFormatDate(Now)
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                            ' txtfromdate.Attributes.Add("Onchange", "return CheckTodate();")
                            lblsearch.Text = " where requestdate between '" & objcommon.GetUSFormatDate(Me.txtfromdate.Text) & "' and '" & objcommon.GetUSFormatDate(Me.txttodate.Text) & "' and statusid='Open'"
                            Call BindAnnexure("clientname")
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

        '******************************
        'Binds a Data Grid '
        '******************************
        Private Overloads Sub BindAnnexure(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Annexure
            Dim ds As New DataSet


            If Not lblsearch.Text.Equals("") Then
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

            ds = Obj.Annexure8Detail()
            dgannexure8.DataSource = ds
            dgannexure8.DataBind()

            ' Get and Sets the record count and page defenition

            Call PagePosition.PageInfo(dgannexure8.PageCount, dgannexure8.CurrentPageIndex, ds.Tables(0).Rows.Count)
            Obj.Dispose()
            ds.Dispose()
        End Sub

        '********************************************************************
        'dgannexure8_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgannexure8.PageIndexChanged
            dgannexure8.CurrentPageIndex = e.NewPageIndex
            Call BindAnnexure(Nothing)
        End Sub 'dgtm_PageIndexChanged
        '**********************************************************************************
        'dgannexure8_ItemDataBound called when Item gets bound to a datagrid
        '**********************************************************************************
        Private Sub dgannexure8_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgannexure8.ItemDataBound
            Dim cmddel, cmdclose As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim annexure8id As Integer
            Dim statusid As String
            Dim hlview As HyperLink


            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    annexure8id = Me.dgannexure8.DataKeys(e.Item.ItemIndex)
                    statusid = CType(e.Item.FindControl("hdnstatusid"), HiddenField).Value
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmdclose = CType(e.Item.FindControl("cmdclose"), ImageButton)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    If statusid = "Open" Then

                        cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'


                        hledit.ToolTip = "Edit Information"
                        hledit.NavigateUrl = "frmaddannexure.aspx?flg=2&id=" & annexure8id

                        cmddel.Visible = True
                        hledit.Visible = True
                        cmdclose.Visible = True
                    Else
                        cmdclose.Visible = False
                        cmddel.Visible = False
                        hledit.Visible = False
                    End If

                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Information"
                    hlview.Attributes.Add("href", "javascript:viewAnnexure(" & annexure8id & ");")

                Case (ListItemType.AlternatingItem)
                    annexure8id = Me.dgannexure8.DataKeys(e.Item.ItemIndex)
                    statusid = CType(e.Item.FindControl("hdnstatusid"), HiddenField).Value
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    cmdclose = CType(e.Item.FindControl("cmdclose"), ImageButton)
                    If statusid = "Open" Then

                        cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'


                        hledit.ToolTip = "Edit Information"
                        hledit.NavigateUrl = "frmaddannexure.aspx?flg=2&id=" & annexure8id

                        cmddel.Visible = True
                        hledit.Visible = True
                        cmdclose.Visible = True
                    Else
                        cmdclose.Visible = False
                        cmddel.Visible = False
                        hledit.Visible = False
                    End If

                    hlview = CType(e.Item.FindControl("hlview"), HyperLink)
                    hlview.ToolTip = "View Information"
                    hlview.Attributes.Add("href", "javascript:viewAnnexure(" & annexure8id & ");")
            End Select

        End Sub
       
        '**********************************************************************************************************************
        ''Gets key value (i.e.atmid )of Seletecd record from DataGrid and Delete atm from Database 
        '**********************************************************************************************************************
        Public Sub dgannexure8_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgannexure8.DeleteCommand
            Dim annexure8id As Integer
            Dim Obj As New BrinksArya.BusinessLogicLayer.Annexure
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            annexure8id = dgannexure8.DataKeys(e.Item.ItemIndex)

            Try
                Obj.Annexure8ID = annexure8id
                ExceptionId = Obj.Delete

                If ExceptionId = -1 Then
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('Contact Admin')<" & "/" & "script>"
                    Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    'ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))

                ElseIf ExceptionId = -2 Then
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('This request cannot be deleted because it is already deleted.')<" & "/" & "script>"
                    Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Call BindAnnexure(Nothing)
                ElseIf ExceptionId = -3 Then
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('This request cannot be deleted because it is closed.')<" & "/" & "script>"
                    Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Call BindAnnexure(Nothing)
                ElseIf ExceptionId = 1 Then
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('Request deleted successfully.')<" & "/" & "script>"
                    Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Call BindAnnexure(Nothing) ' Binds the datagrid with remainig record
                End If
                'If ExceptionId < 0 Then
                '    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                'Else
                'Call BindAnnexure(Nothing) ' Binds the datagrid with remainig record
                'End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Dim objc As New BrinksArya.BusinessLogicLayer.Common

                objc.Dispose()
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Public Sub dgannexure8_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgannexure8.ItemCommand
            Dim annexure8id As Integer
            Dim Obj As New BrinksArya.BusinessLogicLayer.Annexure
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""





            Try
                If e.CommandName = "Close" Then
                    annexure8id = dgannexure8.DataKeys(e.Item.ItemIndex)
                    Obj.Annexure8ID = annexure8id
                    ExceptionId = Obj.Close
                    'If ExceptionId < 0 Then
                    '    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                    If ExceptionId = -1 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Contact Admin')<" & "/" & "script>"
                        Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        'ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))

                    ElseIf ExceptionId = -2 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Request can not be closed as it has been already closed.')<" & "/" & "script>"
                        Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ElseIf ExceptionId = 1 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Request closed successfully.')<" & "/" & "script>"
                        Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Call BindAnnexure(Nothing) ' Binds the datagrid with remainig record
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Dim objc As New BrinksArya.BusinessLogicLayer.Common

                objc.Dispose()
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAnnexure(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAnnexure(imgbtn.CommandName)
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
        '***************************************
        'bind datagrid with filtered records
        '***************************************
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                Me.dgannexure8.CurrentPageIndex = 0

                If Not Me.txtfromdate.Text.ToString().Equals("") And Not Me.txttodate.Text.ToString().Equals("") Then
                    strQuery.Append("where requestdate between '" & ObjCommon.GetUSFormatDate(Me.txtfromdate.Text) & "' and '" & ObjCommon.GetUSFormatDate(Me.txttodate.Text) & "'")
                End If

                If Not Me.txtclientname.Text.ToString().Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE clientname like '%" & ObjCommon.StringHandler(Me.txtclientname.Text.Trim) & "%'") Else strQuery.Append(" AND clientname like '%" & ObjCommon.StringHandler(Me.txtclientname.Text.Trim) & "%'")
                End If

                If Me.ddloncallbeat.SelectedItem.Value <> 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE isoncall = " & IIf(Me.ddloncallbeat.SelectedItem.Text = "On Call", 1, 0)) Else strQuery.Append(" and isoncall = " & IIf(Me.ddloncallbeat.SelectedItem.Text = "On Call", 1, 0))
                End If

                If Me.ddlfeasible.SelectedItem.Value <> 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE isfeasible = " & IIf(Me.ddlfeasible.SelectedItem.Text = "Yes", 1, 0)) Else strQuery.Append(" and isfeasible = " & IIf(Me.ddlfeasible.SelectedItem.Text = "Yes", 1, 0))
                End If

              
                If Me.ddlstatus.SelectedItem.Value <> "0" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE statusid = '" & Me.ddlstatus.SelectedItem.Text & "'") Else strQuery.Append(" and statusid = '" & Me.ddlstatus.SelectedItem.Text & "'")
                End If

                lblsearch.Text = strQuery.ToString

                Call BindAnnexure(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub

    End Class
End Namespace