Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class ViewBatch
        Inherits System.Web.UI.Page
        Private Image As String
        Private batchid As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "Batch Details Screen"

            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("ViewBatch.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                            ' txtfromdate.Attributes.Add("Onchange", "return CheckTodate();")
                            'ibsearch.Attributes.Add("onClick", "return CheckTodate(); ")
                            'txtfromdate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txtfromdate.ClientID & "','From ');")
                            'txttodate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txttodate.ClientID & "','To ');")

                            Me.dgcdp.CurrentPageIndex = 0
                            dgcdp.PagerStyle.Mode = PagerMode.NumericPages
                            dgcdp.PageSize = 16 'PAGE_SIZE
                            dgcdp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            BindBranch()
                            Bindbatchno()
                            BindCustomer(-1)
                            'BindBillCustomer()
                            ddlbranch.ClearSelection()
                            getvalues()
                            'ddlbranch.Items.FindByValue(0).Selected = True
                            'lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            BindCDP("branchname")

                            'txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            'txttodate.Text = objcommon.getBritishFormatDate(Now())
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

        Sub getvalues()
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            ddlbranch.Items.FindByValue(Request.QueryString("branchid")).Selected = True
            ddlbatch.Items.FindByValue(Request.QueryString("batchid")).Selected = True
            batchid = ddlbatch.SelectedItem.Value
            txtfromdate.Text = Request.QueryString("fromdate")
            txttodate.Text = (Request.QueryString("todate"))
            BindCustomer(Request.QueryString("branchid"))
            objcommon.Dispose()
        End Sub
        Private Sub BindBatch()
            Dim O As New BrinksArya.BusinessLogicLayer.Batch
            Dim ds As New DataSet
            Dim query As String
            query = " select distinct batchnumber from V_CdpBatchNo"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            ddlbatch.DataSource = ds 'O.GetbatchNo(False)
            ddlbatch.DataBind()
        End Sub
        Sub Bindbatchno()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Batch
            ddlbatch.DataSource = Obj.GetbatchNo(True)
            ddlbatch.DataBind()
            Obj.Dispose()
        End Sub
        'Private Sub BindBillCustomer()
        '    Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
        '    O.OrderBy = "order by billtocustomer"
        '    ddlbilltocust.DataSource = O.GetCitCustomer(True)
        '    ddlbilltocust.DataBind()
        'End Sub
        '******************************
        'Binds a Customer dropdownlist'
        '******************************
        Sub BindCustomer(ByVal branchid As Integer)

            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataBind()
            objbank.Dispose()
        End Sub
        '******************************
        'Binds a Data Grid '
        '******************************
        Private Overloads Sub BindCDP(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Batch
            If lblsearch.Text.Equals("") Then
                Obj.WhereClause = " where batchmasterid =" & Request.QueryString("batchid")
            Else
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

            Dim GetAtm As ArrayList = Obj.GetbatchDetail(False)

            dgcdp.DataSource = GetAtm
            dgcdp.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, GetAtm.Count)
            Obj.Dispose()

        End Sub 'BindATM
        '******************************
        'Binds a Branch dropdownlist'
        '******************************
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcdp.PageIndexChanged
            dgcdp.CurrentPageIndex = e.NewPageIndex
            Call BindCDP(Nothing)
        End Sub 'dgtm_PageIndexChanged

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCDP(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCDP(imgbtn.CommandName)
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
       
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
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
        Private Sub dgcdp_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindCustomer(ddlbranch.SelectedItem.Value)
        End Sub
        Private Sub dgcdp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim imgaddpickup, imgigbatch As HyperLink
            Dim hladd As HyperLink
            Dim lblmasterid, lblcdpid, lblpickupdate, lblstopid As New Label
            Dim atmid, statusid As Integer
            Dim lbldslip, lblphy As String
            Dim txtdiff As Label

            Dim hlview As HyperLink
            Dim imgdt As HtmlImage

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    'FindControl() finds a control in the datagrid'
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                    imgaddpickup = CType(e.Item.FindControl("imgpu"), HyperLink)
                    imgaddpickup.NavigateUrl = "AddPickup.aspx?flg=1&batchid=" & batchid
                Case ListItemType.Item

                    'FindControl() finds a control in the datagrid'
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                    lblmasterid = CType(e.Item.FindControl("lblmasterid"), Label)
                    lblcdpid = CType(e.Item.FindControl("lblcdpid"), Label)
                    lblpickupdate = CType(e.Item.FindControl("lblpickupdate"), Label)
                    lblstopid = CType(e.Item.FindControl("lblstopid"), Label)

                  
                    imgigbatch = CType(e.Item.FindControl("imgigbatch"), HyperLink)
                    imgigbatch.ToolTip = "Ignore Pickup"
                    imgigbatch.NavigateUrl = "Ignorepickup.aspx?flg=1&cdpid= " & lblcdpid.Text & " &name=" & lblstopid.Text & "&date=" & lblpickupdate.Text




                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                   
                    lblmasterid = CType(e.Item.FindControl("lblmasterid"), Label)
                    lblcdpid = CType(e.Item.FindControl("lblcdpid"), Label)
                    lblpickupdate = CType(e.Item.FindControl("lblpickupdate"), Label)
                    lblstopid = CType(e.Item.FindControl("lblstopid"), Label)
                    imgigbatch = CType(e.Item.FindControl("imgigbatch"), HyperLink)
                    imgigbatch.ToolTip = "Ignore Pickup"
                    imgigbatch.NavigateUrl = "Ignorepickup.aspx?flg=1&cdpid=" & lblcdpid.Text & "&name=" & lblstopid.Text & "&date=" & lblpickupdate.Text



            End Select
        End Sub
        '**********************************************************************************************************************
        ''Gets key value (i.e.atmid )of Seletecd record from DataGrid and Delete atm from Database 
        '**********************************************************************************************************************
        Public Sub dgcdp_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcdp.DeleteCommand
            Dim cdpid As String
            Dim Obj As New BrinksArya.BusinessLogicLayer.Batch
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            cdpid = dgcdp.DataKeys(e.Item.ItemIndex)

            Try
                Obj.cdpid = cdpid
                ExceptionId = Obj.Removeone
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindCDP(Nothing) ' Binds the datagrid with remainig record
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
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                dgcdp.CurrentPageIndex = 0
                If Convert.ToInt32(ddlbranch.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                Else
                    If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(" and branchid=" & Session("branchid"))
                End If

                If Convert.ToInt32(ddlcustname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value))
                End If


                If Convert.ToInt32(ddlbatch.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE batchmasterid =" & ObjCommon.StringHandler(ddlbatch.SelectedItem.Value)) Else strQuery.Append(" and batchmasterid =" & ObjCommon.StringHandler(ddlbatch.SelectedItem.Value))

                End If
               

                lblsearch.Text = strQuery.ToString

                Call BindCDP(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
        Public Function GetDate(ByVal Date1 As Date) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function

    End Class
End Namespace

