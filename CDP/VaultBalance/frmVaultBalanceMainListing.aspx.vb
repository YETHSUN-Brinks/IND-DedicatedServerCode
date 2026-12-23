Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Imports System.Globalization

Namespace BASS
    Partial Class frmVaultBalanceMainListing

        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean



        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Call BindVaultEntries("billtocustomer,customername,stopname")
            Master.Page.Title = "CDP Rule "
            Try
                If Not Page.IsPostBack Then

                    txtFromdate.Text = DateTime.Today.ToString("dd/MM/yyyy")
                    txtTodate.Text = DateTime.Today.ToString("dd/MM/yyyy")
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("frmVaultBalanceMainListing.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                            ' txtfromdate.Attributes.Add("Onchange", "return CheckTodate();")
                            'Call BindBranch()
                            'Call BindBillCustomer()
                            Call BindVaultEntries("billtocustomer,customername,stopname")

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
        'Private Sub BindBranch()
        '    Dim o As New BrinksArya.BusinessLogicLayer.Branch
        '    o.WhereClause = Session("BRANCH_IDS")
        '    Me.ddlbranch.DataSource = o.Getbranch(True)
        '    Me.ddlbranch.DataBind()
        '    o.Dispose()
        'End Sub
        'Private Sub BindBillCustomer()
        '    Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
        '    O.OrderBy = "order by billtocustomer"
        '    ddlbilltocust.DataSource = O.GetCitCustomer(True)
        '    ddlbilltocust.DataBind()
        'End Sub
        '******************************
        'Binds a Customer dropdownlist'
        '******************************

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
        Private Overloads Sub BindVaultEntries(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.FixVariableRule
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


            Dim sqlParams(3) As SqlParameter
            sqlParams(0) = New SqlParameter("@branchid", Me.ddlbranch.SelectedItem.Value)
            sqlParams(1) = New SqlParameter("@fromVaultDate", Me.txtFromdate.Text)
            sqlParams(2) = New SqlParameter("@toVaultDate", Me.txtTodate.Text)
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspGetVaultEnriesMainListing_CDPVAULT", sqlParams)

           'Updated by wasim 30-10-2024 sorting
           If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
           Dim sortedRows = ds.Tables(0).AsEnumerable().OrderByDescending(Function(row) DateTime.ParseExact(row("vaultdate").ToString(), "dd/MM/yyyy", Nothing)).CopyToDataTable()

         ' Bind the sorted DataTable to the grid
           dgVaultEntry.DataSource = sortedRows
         Else
        ' Create an empty DataTable with the same structure as the original
          Dim emptyTable As DataTable = ds.Tables(0).Clone()
          dgVaultEntry.DataSource = emptyTable
         End If

         dgVaultEntry.DataBind()

         'OlD one 
         'dgVaultEntry.DataSource = ds
         'dgVaultEntry.DataBind()

            ' Get and Sets the record count and page defenition

            Call PagePosition.PageInfo(dgVaultEntry.PageCount, dgVaultEntry.CurrentPageIndex, ds.Tables(0).Rows.Count)
            Obj.Dispose()

        End Sub



        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgVaultEntry_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgVaultEntry.PageIndexChanged
            dgVaultEntry.CurrentPageIndex = e.NewPageIndex
            Call BindVaultEntries(Nothing)
        End Sub 'dgtm_PageIndexChanged
        '**********************************************************************************
        'dgatm_ItemDataBound called when Item gets bound to a datagrid
        '**********************************************************************************
        Private Sub dgVaultEntry_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgVaultEntry.ItemDataBound
            Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            'Dim hledit As HyperLink
            Dim hdnvaulid As HiddenField

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls JavaScript function to confirm to delete this record'

                    hdnvaulid = CType(e.Item.FindControl("hdnvaulid"), HiddenField)

                    If Session("IsDeleteAllowed") = 1 Then
                        Dim isDeleteIconVisible As Integer = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "isDeleteIconVisible"))
                        If isDeleteIconVisible = 1 Then
                            cmddel.Visible = True
                        Else
                            cmddel.Visible = False
                        End If
                    Else
                        cmddel.Visible = False
                    End If



                    'Uncomment the following lines if you need to set properties for hledit HyperLink
                    'hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'hledit.ToolTip = "Edit Information"
                    'hledit.NavigateUrl = "FRMFix.aspx?flg=2&billcustid=" & hdnBillCutId.Value & "&custid=" & hdnCustId.Value & "&branchid=" & hdnBranchId.Value & "&stopid=" & hdnStopId.Value

                Case ListItemType.AlternatingItem
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls JavaScript function to confirm to delete this record'

                    hdnvaulid = CType(e.Item.FindControl("hdnvaulid"), HiddenField)

                    If Session("IsDeleteAllowed") = 1 Then
                        Dim isDeleteIconVisible As Integer = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "isDeleteIconVisible"))

                        If isDeleteIconVisible = 1 Then
                            cmddel.Visible = True
                        Else
                            cmddel.Visible = False
                        End If
                    Else
                        cmddel.Visible = False
                    End If



                    'Uncomment the following lines if you need to set properties for hledit HyperLink
                    'hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    'hledit.ToolTip = "Edit Information"
                    'hledit.NavigateUrl = "FRMFix.aspx?flg=2&billcustid=" & hdnBillCutId.Value & "&custid=" & hdnCustId.Value & "&branchid=" & hdnBranchId.Value & "&stopid=" & hdnStopId.Value
            End Select
        End Sub

        '**********************************************************************************************************************
        ''Gets key value (i.e.atmid )of Seletecd record from DataGrid and Delete atm from Database 
        '**********************************************************************************************************************
        Public Sub dgVaultEntry_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgVaultEntry.DeleteCommand

            Dim vaultid As String = dgVaultEntry.DataKeys(e.Item.ItemIndex)
            Dim Logged_By As Integer = Convert.ToInt32(Session("UserId"))
            Dim Logged_On As String = DateTime.Now.ToString("MM/dd/yyyy")
            Dim Action As String = "Delete"

            DeleteCDPVaultEntry(vaultid, Logged_By, Logged_On, Action)
            BindVaultEntries(Nothing)


            'Dim vaultid As String
            'Dim Obj As New BrinksArya.BusinessLogicLayer.FixVariableRule

            'Dim ExceptionId As Integer
            'Dim ErrMsg As String = ""

            'vaultid = dgVaultEntry.DataKeys(e.Item.ItemIndex)

            'Try
            '    Obj.stopid = vaultid
            '    ExceptionId = Obj.DeleteRule
            '    If ExceptionId = 1 Then
            '        Dim jscript As String
            '        jscript = "<script language=JavaScript>alert('Rule has been deleted successfully.')</script>"
            '        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            '        Call BindVaultEntries(Nothing) ' Binds the datagrid with remainig record
            '    ElseIf ExceptionId = -1 Then
            '        Dim jscript As String
            '        jscript = "<script language=JavaScript>alert('Rule Not Exists.')</script>"
            '        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            '    ElseIf ExceptionId = -2 Then
            '        Dim jscript As String
            '        jscript = "<script language=JavaScript>alert('Contact Admin.')</script>"
            '        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            '    Else

            '    End If
            'Catch er As Exception
            '    Call TrapError(er)
            'Finally
            '    Dim objc As New BrinksArya.BusinessLogicLayer.Common

            '    objc.Dispose()
            '    Obj.Dispose()
            '    If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            'End Try
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindVaultEntries(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindVaultEntries(imgbtn.CommandName)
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

                Call BindVaultEntries(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub

        Protected Sub ViewMis(ByVal sender As Object, ByVal e As EventArgs)
    Dim linkButton As LinkButton = TryCast(sender, LinkButton)

    If linkButton IsNot Nothing Then
        Dim vaultDate As String = linkButton.CommandArgument

        If String.IsNullOrEmpty(vaultDate) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Vault date is empty.');", True)
            Return
        End If

        Dim parsedDate As DateTime
        If Not DateTime.TryParseExact(vaultDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Invalid vault date format. Please enter a date in the format dd/MM/yyyy.');", True)
            Return
        End If

        Dim branchId As String = ddlbranch.SelectedValue

        If branchId = "0" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Please select a branch.');", True)
            Return
        End If

        Response.Redirect("~/vaultbalance/ViewNKGSBMIS.aspx?vaultDate=" & Server.UrlEncode(parsedDate.ToString("MM-dd-yyyy")) & "&branchId=" & Server.UrlEncode(branchId))
    End If
End Sub

         Protected Sub ViewDataEntry(ByVal sender As Object, ByVal e As EventArgs)
     Dim linkButton As LinkButton = TryCast(sender, LinkButton)

     If linkButton IsNot Nothing Then
         Dim args() As String = linkButton.CommandArgument.Split(","c)
         If args.Length = 3 Then
             Dim vaultid As String = args(0)
             Dim vaultDate As String = args(1)
             Dim branchid As String = args(2)

             If String.IsNullOrEmpty(vaultDate) Then
                 ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Vault date Not Found.');", True)
                 Return
             End If

             If String.IsNullOrEmpty(vaultid) Then
                 ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Vault ID Not found.');", True)
                 Return
             End If

             Response.Redirect("~/vaultbalance/frmVaultEntry.aspx?vaultid=" & Server.UrlEncode(vaultid) & "&vaultDate=" & Server.UrlEncode(vaultDate) & "&branchid=" & Server.UrlEncode(branchid))
         Else
             ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Invalid CommandArgument.');", True)
         End If
     End If
 End Sub

        'Protected Sub DeleteEntry(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs)


        'End Sub

        Private Sub DeleteCDPVaultEntry(vaultid As Integer, Logged_By As Integer, Logged_On As String, Action As String)
            Dim retstatus As Integer
            Dim retmessage As String
            Dim connectionstring As String = ConfigurationManager.AppSettings("ConnectionString")

            Using connection As New SqlConnection(connectionstring)
                Using command As New SqlCommand("uspDeleteEntry_CDPVAULT", connection)
                    command.CommandType = CommandType.StoredProcedure

                    command.Parameters.AddWithValue("@vaultid", vaultid)
                    command.Parameters.AddWithValue("@loggedon", Logged_On)
                    command.Parameters.AddWithValue("@loggedby", Logged_By)
                    command.Parameters.AddWithValue("@action", Action)
                    command.Parameters.Add("@retStatus", SqlDbType.Int).Direction = ParameterDirection.Output
                    command.Parameters.Add("@retMessage", SqlDbType.NVarChar, 1000).Direction = ParameterDirection.Output

                    connection.Open()
                    command.ExecuteNonQuery()

                    retstatus = Convert.ToInt32(command.Parameters("@retstatus").Value)
                    retmessage = Convert.ToString(command.Parameters("@retMessage").Value)

                    If retstatus = 1 Then
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('" & retmessage & "');", True)

                    Else
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Error: " & retmessage & "');", True)
                    End If

                End Using
            End Using
        End Sub





    End Class
End Namespace