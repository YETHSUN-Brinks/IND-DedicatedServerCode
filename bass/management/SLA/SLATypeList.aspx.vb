Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer.SLA
Namespace BASS
    Partial Class management_SLA_SLATypeList
        Inherits System.Web.UI.Page

        Private Image_Name As String = Nothing
        Private Image As String
        Private ViewFlag As Boolean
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

        Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            Master.Page.Title = "SLA"
            Try


                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("SLATypeList.aspx")

                    
                    Call bindBillCust()
                    Call bindCust(-1, -1)

                    If RetValue <= 0 Then
                        ViewFlag = True

                        
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            SortOrder = "order by billtocustomer"
                            dgsla.CurrentPageIndex = 0
                            dgsla.PagerStyle.Mode = PagerMode.NumericPages
                            dgsla.PageSize = PAGE_SIZE
                            dgsla.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call BindSLA("billtocustomer")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                'Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../Blankpage.aspx")
            End Try
        End Sub


        Public Sub bindCust(ByVal billtocustomerid As String, ByVal branchid As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") "
            ddlServiceCust.DataSource = obj.GetATMCustomerCBR(True)
            Me.ddlServiceCust.DataBind()
            obj.Dispose()
        End Sub

        Public Sub bindBillCust()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            obj.OrderBy = " order by billtocustomer"
            'obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") "
            ddlBillTocust.DataSource = obj.GetAtmBillToCustomer(True)
            Me.ddlBillTocust.DataBind()
            obj.Dispose()

        End Sub

        Private Overloads Sub BindSLA(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.SLA

            Obj.whereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.orderby = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Obj.orderby = "Order by " & SortOrder
                Image = IMAGE_UP
            End If
            Dim GetVeh As ArrayList = Obj.GetSLA

            dgsla.DataSource = GetVeh
            dgsla.DataBind()

            Call PagePosition.PageInfo(dgsla.PageCount, dgsla.CurrentPageIndex, GetVeh.Count)
            Obj.Dispose()
        End Sub

        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgsla_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgsla.PageIndexChanged
            dgsla.CurrentPageIndex = e.NewPageIndex
            Call BindSLA(Nothing)
        End Sub
        Private Sub dgsla_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgsla.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim slaid As Integer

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
                    slaid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "SLAedit.aspx?flg=2&&id=" & slaid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    slaid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "SLAedit.aspx?flg=2&id=" & slaid
            End Select

        End Sub 'dgsla_ItemDataBound

        Public Sub dgsla_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgsla.DeleteCommand
            Dim Slaid As Integer        'cityid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            Slaid = dgsla.DataKeys(e.Item.ItemIndex)
            Dim Obj As New BrinksArya.BusinessLogicLayer.SLA
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                'Get the Department id of the record to be deleted
                Obj.slaid = Slaid
                ExceptionId = Obj.Delete
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindSLA(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgcity_DeleteCommand'Private Sub bindgrid1()
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindSLA(imgbtn.CommandName)
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dgsla.CurrentPageIndex = 0
            Try

                dgsla.CurrentPageIndex = 0
                If ddlBillTocust.SelectedValue > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE isdeleted=0 and billtocustomerid = " & ddlBillTocust.SelectedValue) Else strQuery.Append(" and isdeleted=0 and billtocustomerid = " & ddlBillTocust.SelectedValue)
                End If

                If ddlServiceCust.SelectedValue > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE  isdeleted=0 and servicecustomrid = " & ddlServiceCust.SelectedValue) Else strQuery.Append(" and isdeleted=0 and servicecustomrid = " & ddlServiceCust.SelectedValue)
                End If

                If Not txtSLAtype.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE isdeleted=0 and SLAtype like '%" & ObjCommon.StringHandler(txtSLAtype.Text) & "%'") Else strQuery.Append(" and isdeleted=0 and SLAtype like '%" & ObjCommon.StringHandler(txtSLAtype.Text) & "%'")
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindSLA(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindSLA(imgbtn.CommandName)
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

        Protected Sub ddlBillTocust_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBillTocust.SelectedIndexChanged
            bindCust(ddlBillTocust.SelectedValue, 0)
        End Sub
    End Class
End Namespace
