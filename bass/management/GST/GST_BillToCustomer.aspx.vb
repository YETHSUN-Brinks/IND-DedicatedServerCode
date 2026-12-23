'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\cit\bill\Stub_billtocustomer_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\cit\bill\billtocustomer.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS
    Class GST_BillToCustomer
        Inherits System.Web.UI.Page

        Protected WithEvents txtnetworkcode As TextBox
        Private ViewFlag As Boolean
        Private Image_Name As String = Nothing
        Private Image As String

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

            Master.Page.Title = "GST Billing Customer Details"
            Try
                ' txtnetwork.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("GST_BillToCustomer.aspx")
                    ' RetValue = BassMst.GetPermission("BillToCustomer.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8

                            SortOrder = "order by billtocustomer"
                            dgcit.CurrentPageIndex = 0
                            dgcit.PagerStyle.Mode = PagerMode.NumericPages
                            dgcit.PageSize = PAGE_SIZE
                            dgcit.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            lblsearch.Text = " where 1=2"
                            Call BindCit("billtocustomer")
                            'bindzonename()
                            ' bindcountryname()
                            '' ddlcountryname.Items.FindByValue(Session("countryid")).Selected = True
                            '' bindstatename()
                            customerName()
                            bindstate()
                       


                        End If
                    End If
                End If
            
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub bindstate()
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.GST_BilltoCust

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objstatename.orderby = " Order by statename"
            ddlstatename.DataSource = Objstatename.GetCitstate(True) 'Objcityname.Getcity(True)
            ddlstatename.DataBind()
            Objstatename.Dispose()
            ObjCommon.Dispose()
        End Sub





        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            'Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            'Me.ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            'Me.ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad
        Private Overloads Sub BindCit(ByVal ComandName As String)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.GST_BilltoCust

            Objcit.WhereClause = lblsearch.Text
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objcit.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objcit.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetArrya As ArrayList = Objcit.GETCustomer(False)
            dgcit.DataSource = GetArrya
            dgcit.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgcit.PageCount, dgcit.CurrentPageIndex, GetArrya.Count)
            Objcit.Dispose()

        End Sub 'BindCit


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgcit_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcit.PageIndexChanged
            dgcit.CurrentPageIndex = e.NewPageIndex
            Call BindCit(Nothing)
        End Sub 'dgtm_PageIndexChanged
        Private Sub customerName()
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.GST_BilltoCust

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objstatename.orderby = " Order by statename"
            ddlCustomerName.DataSource = Objstatename.GetCustomerName(True) 'Objcityname.Getcity(True)
            ddlCustomerName.DataBind()
            Objstatename.Dispose()
            ObjCommon.Dispose()
        End Sub
        Private Sub dgcit_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcit.ItemDataBound
            Dim cmddel As ImageButton
            Dim ibsort As ImageButton
            Dim hledit As HyperLink
            Dim hladd As HyperLink
            Dim Networkid As Integer

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                    hladd = CType(e.Item.FindControl("hladd"), HyperLink)
                    'GST_EditBillToCustomer.aspx?flg=1'
                  
                    hladd.ToolTip = ADD_RECORD
                Case ListItemType.Item
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    Networkid = dgcit.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "GST_EditBillToCustomer.aspx?flg=2&id=" & Networkid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    Networkid = dgcit.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "GST_EditBillToCustomer.aspx?flg=2&id=" & Networkid
            End Select

        End Sub 'dgcit_ItemDataBound
        Public Sub dgcit_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcit.DeleteCommand
            Dim customerid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            customerid = dgcit.DataKeys(e.Item.ItemIndex)
            Dim objcit As New BrinksArya.BusinessLogicLayer.GST_BilltoCust

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                objcit.billtocustomerid = customerid
                ExceptionId = objcit.Delete
                ObjCommon.UpdateBillToCustomerForXml()
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindCit(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                objcit.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub      'dgcit_DeleteCommand

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCit(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCit(imgbtn.CommandName)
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

            Try
                dgcit.CurrentPageIndex = 0
                If Convert.ToInt32(ddlCustomerName.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtoCustomer like '%" & ObjCommon.StringHandler(ddlCustomerName.SelectedItem.Text) & "%'" + " and isnull(isdeleted,'0') = 0 ") Else strQuery.Append(" and billtoCustomer like '%" & ObjCommon.StringHandler(ddlCustomerName.SelectedItem.Text) & "%'" + " and isnull(isdeleted,'0') = 0 ")
                End If

                If Convert.ToInt32(ddlstatename.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stateid like '%" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value) & "%'" + " and isnull(isdeleted,'0') = 0 ") Else strQuery.Append(" and stateid like '%" & ObjCommon.StringHandler(ddlstatename.SelectedItem.Value) & "%'" + " and isnull(isdeleted,'0') = 0 ")
                End If

                If txtGSTIN.Text <> "" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE GSTIN like '%" & ObjCommon.StringHandler(txtGSTIN.Text) & "%'" + "  and isnull(isdeleted,'0') = 0 ") Else strQuery.Append(" and GSTIN like '%" & ObjCommon.StringHandler(txtGSTIN.Text) & "%'" + "  and isnull(isdeleted,'0') = 0 ")
                End If

                If txtPAN.Text <> "" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE PAN like '%" & ObjCommon.StringHandler(txtPAN.Text) & "%'" + " and isnull(isdeleted,'0') = 0 ") Else strQuery.Append(" and PAN like '%" & ObjCommon.StringHandler(txtPAN.Text) & "%'" + " and isnull(isdeleted,'0') = 0 ")
                End If


                'If Not txtnetworkcode.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then
                    strQuery.Append(" WHERE billtoCustomer like '%'  and isnull(isdeleted,'0') = 0 ")
                End If

                'Else strQuery.Append(" and Networkcode like '%" & ObjCommon.StringHandler(txtnetworkcode.Text) & "%'")
                'End If






                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindCit("billtocustomer")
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
        'Sub bindzonename()

        '    Dim Objzonename As New BASS.BrinksArya.BusinessLogicLayer.zone
        '    Objzonename.OrderBy = " Order by zonename"
        '    ddlzonename.DataSource = Objzonename.Get_zone(True)
        '    ddlzonename.DataBind()

        '    Objzonename.Dispose()

        'End Sub
        'Sub bindcountryname()

        '    Dim Objcountryname As New BASS.BrinksArya.BusinessLogicLayer.country
        '    Objcountryname.OrderBy = " Order by countryname"
        '    ddlcountryname.DataSource = Objcountryname.Getcountry(True)
        '    ddlcountryname.DataBind()
        '    Objcountryname.Dispose()

        'End Sub
        'Sub bindstatename()

        '    Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.state
        '    Objstatename.OrderBy = " Order by statename"
        '    ddlstatename.DataSource = Objstatename.Getstate(True)
        '    ddlstatename.DataBind()

        '    Objstatename.Dispose()

        'End Sub
        'Sub bindcityname()

        '    Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
        '    Objcityname.OrderBy = " Order by cityname"
        '    ddlcityname.DataSource = Objcityname.Getcity(True)
        '    ddlcityname.DataBind()

        '    Objcityname.Dispose()

        'End Sub


        Private Sub dgcit_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcit.ItemCreated
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            End If
            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            End If
        End Sub




        Protected Sub ddlCustomerName_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlCustomerName.SelectedIndexChanged
            If ddlCustomerName.SelectedValue <> "" Then
                Session("CustomerName") = ddlCustomerName.SelectedItem.Text
            End If
        End Sub



        Protected Sub checkcustomName(ByVal sender As Object, ByVal e As EventArgs)
            Dim btnID = DirectCast(sender, HyperLink).ID
            If btnID = "hladd" Then
                If ddlCustomerName.SelectedValue <> "0" And ddlCustomerName.SelectedValue <> "" Then
                Else
                    Page.ClientScript.RegisterStartupScript(Me.[GetType](), "myalert", "alert('Select Customer Name First');", True)
                    Exit Sub
                End If
            End If


        End Sub
    End Class
End Namespace
