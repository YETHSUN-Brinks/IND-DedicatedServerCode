Imports BASS
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class RemovePickup
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Public ChkdItems As String = ""
        Public atmids As String = " "
        Public SortField As String = ""
        Public ChkBxIndex As String = ""
        Public BxChkd As Boolean = False
        Public CheckedItems As ArrayList
        Public Results() As String
        Protected dgItem As DataGridItem
        Protected CheckBox As System.Web.UI.WebControls.CheckBox
        Public dval As Integer
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "CDP Remove Pickup"

            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("RemovePickup.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                            Me.btnsubmit.Attributes.Add("OnClick", " return CheckB('cbatm','Please select atleast one Pickup');")
                            Me.dgcdp.CurrentPageIndex = 0
                            dgcdp.PagerStyle.Mode = PagerMode.NumericPages
                            dgcdp.PageSize = PAGE_SIZE
                            dgcdp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            BindBranch()
                            BindCustomer(-1)
                            BindBatch()
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(0).Selected = True
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            BindCDP("customername")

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
        Private Sub BindBatch()
            Dim O As New BrinksArya.BusinessLogicLayer.Batch
            Dim ds As New DataSet
            Dim query As String
            query = " select distinct batchnumber from V_CdpBatchNo"
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)
            Me.ddlbatch.DataSource = O.GetbatchNo(True)
            ddlbatch.DataBind()
        End Sub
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
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub

        '******************************
        'Binds a Data Grid '
        '******************************
        Private Overloads Sub BindCDP(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Batch
            If lblsearch.Text.Equals("") Then
                Obj.WhereClause = Session("BRANCH_IDS")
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

            Dim Getstop As ArrayList = Obj.GetbatchDetail(False)

            dgcdp.DataSource = Getstop
            dgcdp.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, Getstop.Count)
            Obj.Dispose()

        End Sub 'BindATM

        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcdp.PageIndexChanged
            dgcdp.CurrentPageIndex = e.NewPageIndex
            Call BindCDP(Nothing)
        End Sub 'dgtm_PageIndexChanged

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
        Public Sub dgcdp_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcdp.DeleteCommand
            Dim cdpid As String
            Dim Obj As New BrinksArya.BusinessLogicLayer.IgnoreListing
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            cdpid = dgcdp.DataKeys(e.Item.ItemIndex)

            Try
                Obj.cdpid = cdpid
                ExceptionId = Obj.RollBack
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
                ObjCommon.UpdateAllXml()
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
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE batchnumber=" & ObjCommon.StringHandler(ddlbatch.SelectedItem.Value)) Else strQuery.Append(" and batchnumber =" & ObjCommon.StringHandler(ddlbatch.SelectedItem.Value))

                End If



                lblsearch.Text = strQuery.ToString

                Call BindCDP(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************

        Public Function GetDate(ByVal Date1 As Date) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub dgcdp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemDataBound

            Dim ibsort As ImageButton
           

          
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    'FindControl() finds a control in the datagrid'
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                  
               






            End Select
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
        Function GetCheckBoxValues() As String
            CheckedItems = New ArrayList
            For Each dgItem In dgcdp.Items
                ChkBxIndex = dgcdp.DataKeys(dgItem.ItemIndex)
                CheckBox = dgItem.FindControl("cbatm")
                If CheckBox.Checked Then
                    CheckedItems.Add(ChkBxIndex.ToString())
                Else
                    CheckedItems.Remove(ChkBxIndex.ToString())
                End If
            Next
            Results = CheckedItems.ToArray(GetType(String))
            atmids = String.Join("','", Results)
            Return String.Concat(" '", String.Concat(atmids, "'"))
        End Function
        
        Protected Sub btnsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
            Dim Objstop As New BrinksArya.BusinessLogicLayer.PendingPickup
            Dim atmids As String
            atmids = GetCheckBoxValues()
            Try
                If Page.IsValid = True Then
                    Objstop.cdpids = atmids
                    Objstop.AddedBy = Session("UserId")
                    Objstop.ModifiedBy = Session("UserId")

                    dval = Objstop.RemoveAllPickup
                    If dval >= 0 Then
                        lblmessage.Text = REC_ADDED
                        BindCDP(Nothing)
                    ElseIf dval = -1 Then
                        lblmessage.Text = REC_EXISTS
                        BindCDP(Nothing)
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                        BindCDP(Nothing)
                    End If

                End If

            Catch ex As Exception
                Call TrapError(ex)
            End Try

        End Sub
    End Class
End Namespace
