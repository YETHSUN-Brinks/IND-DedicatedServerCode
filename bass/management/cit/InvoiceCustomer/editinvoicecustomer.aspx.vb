Imports System.Data.SqlClient
Imports System.Text


Namespace BASS


    Public Class editinvoicecustomer
        Inherits System.Web.UI.Page
        Dim dval As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Private Editflg As String
        Private viewflag As Boolean = True

        Protected WithEvents ddlbranchname As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator14 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtaddress As System.Web.UI.WebControls.TextBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim RetVal As Integer = 0
            Master.Page.Title = " Edit Billing customer Details"

            Try
                txtcustname.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "1", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    'RetVal = BassMst.GetPermission("invoicecustomer.aspx")



                    ' Adding new record
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = Now
                    'bindzonename()
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    'BindBranch()
                    'ddlbranchname.ClearSelection()
                    'ddlbranchname.Items.FindByValue(Session("branchid")).Selected = True

                    bindcity()
                    bindbilltocustomer()
                    'If RetVal > 0 Then
                    Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                    If Editflg = "1" Or Editflg = "3" Then
                        'If (RetVal And 2) / 2 Then
                        lbltitle.Text = "You are adding Billing Customer Information"
                        lblmodifiedby.Text = "Added by"
                        lblmodifiedon.Text = "Added on"
                        viewflag = True
                        'Else
                        '    viewflag = False
                        'End If
                        'Mdifying existing record
                    ElseIf Editflg = "2" Then
                        'If (RetVal And 4) / 4 Then
                        lbltitle.Text = "You are modifying Billing Customer Information"
                        Call GetValues()
                        viewflag = True
                        'Else
                        '    viewflag = False
                        'End If
                    End If
                    'End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally

                If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        End Sub 'OnLoad
        'Private Function BindBranch()
        '    Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        '        objbranch.WhereClause = session("BRANCH_IDS")
        '        ddlbranchname.DataSource = objbranch.Getbranch(True)
        '        ddlbranchname.DataBind()
        '        objbranch.Dispose()


        'End Function

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.InvoiceCust
            'Dim itm As New BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection
            Dim dt As New DataTable

            'obj.WhereClause = " where invoicecustomerid = " & Request.QueryString("id")
            obj.invoicecustomerid = If(Request.QueryString("id") Is Nothing, 0, Val(Request.QueryString("id").ToString()))
            obj.invoicecustomer = ""
            obj.billtocustomerid = 0

            dt = obj.GetInvoiceCustomer().Tables(0)

            'ddlbranchname.ClearSelection()
            'If Not ddlbranchname.Items.FindByValue(itm(0).branchid) Is Nothing Then
            '    ddlbranchname.Items.FindByValue(itm(0).branchid).Selected = True
            'End If

            If dt.Rows.Count > 0 Then
                txtcustname.Text = dt.Rows(0)("invoicecustomer")
                txtcustaddress.Text = dt.Rows(0)("address")
                ddlcityname.Items.FindByValue(dt.Rows(0)("cityid")).Selected = True
                ddlbilltocustomer.Items.FindByValue(dt.Rows(0)("billtocustomerid")).Selected = True
                txtpincode.Text = dt.Rows(0)("pincode")
                txttelephone.Text = dt.Rows(0)("phone")
                txtmobileno.Text = dt.Rows(0)("mobile")
                txtfaxno.Text = dt.Rows(0)("fax")
                txtremarks.Text = dt.Rows(0)("remarks")
            End If

            obj.Dispose()
            dt = Nothing
        End Sub

        Private Sub bindcity()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            ddlcityname.Items.Insert(0, New ListItem("--select--", 0))
            'ddlcityname.SelectedIndex = 0
            Objcityname.Dispose()
            ObjCommon.Dispose()
        End Sub

        Private Sub bindbilltocustomer()
            Dim Objbilltocustomer As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objbilltocustomer.OrderBy = " Order by billtocustomer"
            ddlbilltocustomer.DataSource = Objbilltocustomer.GetCitCustomer(True)
            ddlbilltocustomer.DataBind()
            ddlbilltocustomer.Items.Insert(0, New ListItem("--select--", 0))
            Objbilltocustomer.Dispose()
            'ObjCommon.Dispose()
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub

        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.InvoiceCust
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common



            Try
                If Page.IsValid = True Then
                    Objcit.invoicecustomerid = Request.QueryString("id")

                    ' Objcit.branchid = ddlbranchname.SelectedItem.Value
                    Objcit.invoicecustomer = txtcustname.Text
                    Objcit.address = Me.txtcustaddress.Text
                    Objcit.cityid = ddlcityname.SelectedValue.ToString
                    Objcit.pincode = txtpincode.Text
                    Objcit.phone = txttelephone.Text
                    Objcit.mobile = txtmobileno.Text
                    Objcit.fax = txtfaxno.Text
                    Objcit.emailid = String.Empty
                    Objcit.billtocustomerid = ddlbilltocustomer.SelectedValue.ToString
                    'objcit.contactperson = txtcontactperson.Text
                    Objcit.remarks = txtremarks.Text
                    Objcit.AddedBy = Session("UserId")
                    Objcit.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Objcit.Save
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            'objcommon.UpdateinvoicecustomerForXml()
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Objcit.Edit

                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'objcommon.UpdateinvoicecustomerForXml()
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        Objcit.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("invoicecustomer.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then

                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('invoicecustomer.aspx');")
            End If
        End Sub


    End Class

End Namespace
