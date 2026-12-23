'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\cit\bill\Stub_invoicecustomer_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\cit\bill\invoicecustomer.aspx' was also modified to refer to the new class name.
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

    'Public Class invoicecustomer
    Public Class invoicecustomer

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

            Master.Page.Title = "Billing Customer Details"
            Try
                txtInvoiceCustomer.Focus()

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    'RetValue = BassMst.GetPermission("invoicecustomer.aspx")

                    'If RetValue <= 0 Then
                    '    ViewFlag = True
                    'Else
                    'If (RetValue And 1) / 1 Then
                    'Session("IsAddAllowed") = (RetValue And 2) / 2
                    'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                    Session("IsAddAllowed") = 1
                    Session("IsDeleteAllowed") = 1
                    Session("IsEditAllowed") = 1

                    SortOrder = "order by invoicecustomer"
                    dgInvoiceCustomer.CurrentPageIndex = 0
                    dgInvoiceCustomer.PagerStyle.Mode = PagerMode.NumericPages
                    dgInvoiceCustomer.PageSize = PAGE_SIZE
                    dgInvoiceCustomer.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                    lblsearch.Text = " where 1=2"
                    Call BindInvoiceCustomer(txtInvoiceCustomer.Text, Val(ddlbilltocustomer.SelectedValue))
                    bindbilltocustomer()
                    '    Else
                    '    ViewFlag = True
                    'End If

                    'End If
                End If

            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            Me.ddlbilltocustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad
        Private Overloads Sub BindInvoiceCustomer(ByVal InvoiceCustomer As String, ByVal BillToCustomerID As Integer)
            Dim ObjInvoiceCustomer As New BrinksArya.BusinessLogicLayer.InvoiceCust
            ObjInvoiceCustomer.invoicecustomerid = 0
            ObjInvoiceCustomer.invoicecustomer = InvoiceCustomer
            ObjInvoiceCustomer.billtocustomerid = BillToCustomerID
            Dim GetArrya As DataSet = ObjInvoiceCustomer.GetInvoiceCustomer()
            dgInvoiceCustomer.DataSource = GetArrya
            dgInvoiceCustomer.DataBind()
            ' Get and Sets the record count and page defenition
            'Call PagePosition.PageInfo(dgcit.PageCount, dgcit.CurrentPageIndex, GetArrya.Count)
            'Objcit.Dispose()
            ObjInvoiceCustomer.Dispose()

        End Sub 'BindCit


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgcit_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgInvoiceCustomer.PageIndexChanged
            dgInvoiceCustomer.CurrentPageIndex = e.NewPageIndex
            Call BindInvoiceCustomer(txtInvoiceCustomer.Text, Val(ddlbilltocustomer.SelectedValue))
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgInvoiceCustomer_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgInvoiceCustomer.ItemDataBound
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
                    hladd.ToolTip = ADD_RECORD
                Case ListItemType.Item
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    Networkid = dgInvoiceCustomer.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editinvoicecustomer.aspx?flg=2&id=" & Networkid
                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                    Networkid = dgInvoiceCustomer.DataKeys(e.Item.ItemIndex)
                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = EDIT_RECORD
                    hledit.NavigateUrl = "editinvoicecustomer.aspx?flg=2&id=" & Networkid
            End Select

        End Sub 'dgcit_ItemDataBound
        Public Sub dgInvoiceCustomer_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgInvoiceCustomer.DeleteCommand
            Dim customerid As Integer
            'countryid = CType(e.Item.FindControl("hdnlbllocid"), Label).Text
            customerid = dgInvoiceCustomer.DataKeys(e.Item.ItemIndex)
            Dim objcit As New BrinksArya.BusinessLogicLayer.InvoiceCust
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                objcit.invoicecustomerid = customerid
                ExceptionId = objcit.Delete
                'ObjCommon.UpdateinvoicecustomerForXml()

                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call BindInvoiceCustomer(txtInvoiceCustomer.Text, Val(ddlbilltocustomer.SelectedValue)) ' Binds the datagrid with remainig record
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
            Call BindInvoiceCustomer(txtInvoiceCustomer.Text, Val(ddlbilltocustomer.SelectedValue))
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindInvoiceCustomer(txtInvoiceCustomer.Text, Val(ddlbilltocustomer.SelectedValue))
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
                dgInvoiceCustomer.CurrentPageIndex = 0

                ' Bind the data grid with filtered records
                Call BindInvoiceCustomer(txtInvoiceCustomer.Text, Val(ddlbilltocustomer.SelectedValue))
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

        Sub bindbilltocustomer()

            Dim Objbilltocustomer As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objbilltocustomer.OrderBy = " Order by billtocustomer"
            ddlbilltocustomer.DataSource = Objbilltocustomer.GetCitCustomer(True)
            ddlbilltocustomer.DataBind()
            ddlbilltocustomer.Items.Insert(0, New ListItem("--select--", 0))
            Objbilltocustomer.Dispose()

        End Sub


        Private Sub dgInvoiceCustomer_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgInvoiceCustomer.ItemCreated
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.SelectedItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='white';")
            End If
            If e.Item.ItemType = ListItemType.AlternatingItem Then
                e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='#eeeeee';")
            End If
        End Sub
    End Class

End Namespace
