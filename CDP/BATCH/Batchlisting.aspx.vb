

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BAIPL.DataAccessLayer.SqlHelper
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS
    Partial Class StopEntry
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "Batchlisting Screen"

            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("Batchlisting.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                           
                            Me.dgcdp.CurrentPageIndex = 0
                            dgcdp.PagerStyle.Mode = PagerMode.NumericPages
                            dgcdp.PageSize = 16 'PAGE_SIZE
                            dgcdp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            BindBranch()
                            Bindbatchno()
                            BindCDP("branchname")
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            txttodate.Text = objcommon.getBritishFormatDate(Now())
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

            If lblsearch.Text.Equals("") Then
                Obj.WhereClause = ""
            Else
                Obj.WhereClause = lblsearch.Text
            End If
            Dim Getbatch As ArrayList = Obj.Getbatches(False)
            dgcdp.DataSource = Getbatch
            dgcdp.DataBind()
            Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, Getbatch.Count)
            Obj.Dispose()
        End Sub 'BindATM
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub
        Sub Bindbatchno()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Batch
            ddlbatchno.DataSource = Obj.GetbatchNo(True)
            ddlbatchno.DataBind()
            Obj.Dispose()
        End Sub

        Private Sub dgcdp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemDataBound
            Dim cmdview, cmdadd, cmdedit As HyperLink
            Dim cmddel As ImageButton
            Dim lblbatchid, branch, branchid, batchno, fromdate, todate As String
            Dim batchid As Integer
            Dim ibsort As ImageButton
            Select Case e.Item.ItemType
               
                Case ListItemType.Header
                    'FindControl() finds a control in the datagrid'
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item

                    'FindControl() finds a control in the datagrid'
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmdview = CType(e.Item.FindControl("cmdview"), HyperLink)
                    cmdadd = CType(e.Item.FindControl("cmdadd"), HyperLink)
                    cmdedit = CType(e.Item.FindControl("cmdedit"), HyperLink)
                    lblbatchid = (CType(e.Item.FindControl("lblbatchid"), Label).Text)
                    branchid = (CType(e.Item.FindControl("lblbranchid"), Label).Text)
                    batchno = (CType(e.Item.FindControl("lblbatchnumber"), Label).Text)
                    fromdate = (CType(e.Item.FindControl("lblbatchfromdate"), Label).Text)
                    todate = (CType(e.Item.FindControl("lblbatchtodate"), Label).Text)
                    batchid = Convert.ToInt32(lblbatchid)
                    cmdadd.NavigateUrl = "AddPickup.aspx?&batchid=" & batchid
                    cmdview.NavigateUrl = "ViewBatch.aspx?&batchid=" & batchid & "&branchid=" & branchid & "&batchno=" & batchno & "&fromdate=" & fromdate & "&todate=" & todate
                    cmdedit.NavigateUrl = "editbatch.aspx?&batchid=" & batchid & "&branchid=" & branchid
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                   

                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmdview = CType(e.Item.FindControl("cmdview"), HyperLink)
                    cmdadd = CType(e.Item.FindControl("cmdadd"), HyperLink)
                    cmdedit = CType(e.Item.FindControl("cmdedit"), HyperLink)
                    lblbatchid = (CType(e.Item.FindControl("lblbatchid"), Label).Text)
                    branchid = (CType(e.Item.FindControl("lblbranchid"), Label).Text)
                    batchno = (CType(e.Item.FindControl("lblbatchnumber"), Label).Text)
                    fromdate = (CType(e.Item.FindControl("lblbatchfromdate"), Label).Text)
                    todate = (CType(e.Item.FindControl("lblbatchtodate"), Label).Text)
                    batchid = Convert.ToInt32(lblbatchid)
                    cmdadd.NavigateUrl = "AddPickup.aspx?&batchid=" & batchid
                    cmdview.NavigateUrl = "ViewBatch.aspx?&batchid=" & batchid & "&branchid=" & branchid & "&batchno=" & batchno & "&fromdate=" & fromdate & "&todate=" & todate
                    cmdedit.NavigateUrl = "editbatch.aspx?&batchid=" & batchid & "&branchid=" & branchid
                    cmddel.Attributes.Add("onclick", "return getconfirm();") 'on click of delete it calls java script function to confirm to delete this record'
                   

            End Select
        End Sub
        'End Sub
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcdp.PageIndexChanged
            dgcdp.CurrentPageIndex = e.NewPageIndex
            Call BindCDP(Nothing)
        End Sub 'dgtm_PageIndexChanged
        '**********************************************************************************
        'dgatm_ItemDataBound called when Item gets bound to a datagrid
        '**********************************************************************************
    
        '**********************************************************************************************************************
        ''Gets key value (i.e.atmid )of Seletecd record from DataGrid and Delete atm from Database 
        '**********************************************************************************************************************
      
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
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub dgcdp_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub
        Public Sub dgcdp_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcdp.DeleteCommand
            Dim batchmasterid As String
            Dim Obj As New BrinksArya.BusinessLogicLayer.Batch
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            batchmasterid = dgcdp.DataKeys(e.Item.ItemIndex)

            Try
                Obj.batchmasterid = batchmasterid
                ExceptionId = Obj.Deletebatch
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
                If Not ddlbatchno.SelectedValue = "--Select--" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE batchnumber=" & ObjCommon.StringHandler(ddlbatchno.SelectedItem.Value)) Else strQuery.Append(" and batchnumber =" & ObjCommon.StringHandler(ddlbatchno.SelectedItem.Value))
                End If
                If txtfromdate.Text <> "" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE batchfromdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & "'") Else strQuery.Append(" and batchfromdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & "'")
                End If
                If Not txttodate.Text.Trim.Equals("") And Not txttodate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE batchtodate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'") Else strQuery.Append(" and batchtodate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'")
                End If
                lblsearch.Text = strQuery.ToString

                Call BindCDP(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
    End Class
End Namespace

