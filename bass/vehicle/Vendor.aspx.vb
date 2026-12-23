Imports System
Imports System.Collections
Imports System.Web.UI.WebControls
Imports bass.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS.vehiclehistory
Imports BASS.BrinksArya


Namespace bass


    Partial Class Vendor1
        Inherits System.Web.UI.Page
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

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            'Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            'Dim RetVal As Integer
            Try
                If Not Page.IsPostBack Then
                    If Request.QueryString("flg") = 1 Then
                        lbltitle.Text = "You are adding Vendor Information"
                        txtremarks.MaxLength = Field_Length
                        
                        Call BindBranch()
                        '    Else
                        '        ViewFlag = True
                        '    End If
                        'End If
                    ElseIf Request.QueryString("flg") = 2 Then
                lbltitle.Text = "You are editing Vendor Information"
                txtremarks.MaxLength = Field_Length
                       
                        Call BindBranch()
                        Call GetValues()
                        'Else
                        '    ViewFlag = True
                        'End If
                    End If
                End If
            Catch ex As Exception
                TrapError(ex)
            Finally
                'ObjAuthorize.Dispose()
                If ViewFlag Then Server.Transfer("../Blankpage.aspx")
            End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            Call TrapError(ErrNo, ErrMessage, ErrSource)
            ObjCommon.Dispose()
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError

        Private Function BindBranch()
            Dim objbranch As New BrinksArya.BusinessLogicLayer.Branch
            Try
                objbranch.WhereClause = Session("BRANCH_IDS")
                objbranch.OrderBy = " order by branchname"
                ddlbranch.DataSource = objbranch.GetBranch(True)
                ddlbranch.DataBind()
                Dim vehiclebranchid As Integer = Session("vehiclebranchid")
                If Not ddlbranch.Items.FindByValue(vehiclebranchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(vehiclebranchid).Selected = True
                End If
            Finally
                'objbranch.ObjDataReader.Close()
                'objbranch.ObjDataReader = Nothing
                objbranch.Dispose()
            End Try
        End Function
        Sub ValidateValue()
           
            txtphone.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtmobile.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtext.Attributes.Add("OnKeypress", ONLY_NUMBER)
            txtfax.Attributes.Add("OnKeypress", ONLY_NUMBER)
            lbexit.Attributes.Add("onClick", "return validateForm();")
            lbsubmit.Attributes.Add("onClick", "return validateForm();")

        End Sub
        Private Function GetValues()
            Dim obj As New vendor
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim itm As New VendorCollection
            Try
                obj.WhereClause = " where vendorid ='" & Request.QueryString("id") & "'"
                itm = obj.GetVendor()

                If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
                End If

                txtvendor.Text = itm(0).vendorname
                txtaddr1.Text = itm(0).addr1
                txtaddr2.Text = itm(0).addr2
                txtphone.Text = itm(0).phone
                txtext.Text = itm(0).ext
                txtmobile.Text = itm(0).mobile
                txtfax.Text = itm(0).fax
                txtcperson1.Text = itm(0).contactperson1
                txtcperson2.Text = itm(0).contactperson2
                txtremarks.Text = itm(0).remarks
                txtaccount.Text = itm(0).accountcode
            Finally
                obj.ObjDataReader.Close()
                obj.ObjDataReader = Nothing
                obj.Dispose()
                ObjCommon.Dispose()
                itm = Nothing
            End Try
        End Function

        'Private Function AddRecord()
        '    Dim obj As New vendor
        '    Dim ret As Integer
        '    Try
        '        obj.branchid = ddlbranch.SelectedItem.Value
        '        obj.vendorname = txtvendor.Text
        '        obj.addr1 = txtaddr1.Text
        '        obj.addr2 = txtaddr2.Text
        '        obj.phone = txtphone.Text
        '        obj.ext = txtext.Text
        '        obj.mobile = txtmobile.Text
        '        obj.fax = txtfax.Text
        '        obj.contactperson1 = txtcperson1.Text
        '        obj.contactperson2 = txtcperson2.Text
        '        obj.remarks = txtremarks.Text
        '        obj.Accountcode = txtaccount.Text
        '        obj.AddedBy = Session("Userid")
        '        ret = obj.Save
        '        If ret >= 0 Then
        '            lblmessage.Text = REC_ADDED
        '        Else
        '            lblmessage.Text = REC_EXISTS
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '        'Response.Redirect(qrystr)
        '        'If Request.QueryString("url").Empty Then
        '        'Else
        '        '    Response.Redirect("Request.QueryString("url")")
        '        'End If
        '    End Try

        'End Function
        'Private Function EditRecord()
        '    Dim obj As New vendor
        '    Try
        '        obj.vendorid = Request.QueryString("id")
        '        obj.branchid = ddlbranch.SelectedItem.Value
        '        obj.vendorname = txtvendor.Text
        '        obj.addr1 = txtaddr1.Text
        '        obj.addr2 = txtaddr2.Text
        '        obj.phone = txtphone.Text
        '        obj.ext = txtext.Text
        '        obj.mobile = txtmobile.Text
        '        obj.fax = txtfax.Text
        '        obj.contactperson1 = txtcperson1.Text
        '        obj.contactperson2 = txtcperson2.Text
        '        obj.remarks = txtremarks.Text
        '        obj.Accountcode = txtaccount.Text
        '        obj.ModifiedBy = Session("Userid")
        '        If obj.Edit >= 0 Then
        '            lblmessage.Text = REC_MODIDIED
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        obj.Dispose()
        '    End Try
        'End Function
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick, lbexit.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim obj As New vendor
            Dim retValue As Integer
            Try

                If objcommon.ValidateControl(Page.Validators) = True Then
                    If Request.QueryString("flg") = 1 Then
                        obj.branchid = ddlbranch.SelectedItem.Value
                        Session("vehiclebranchid") = ddlbranch.SelectedItem.Value
                        obj.vendorname = txtvendor.Text
                        obj.addr1 = txtaddr1.Text
                        obj.addr2 = txtaddr2.Text
                        obj.phone = txtphone.Text
                        obj.ext = txtext.Text
                        obj.mobile = txtmobile.Text
                        obj.fax = txtfax.Text
                        obj.contactperson1 = txtcperson1.Text
                        obj.contactperson2 = txtcperson2.Text
                        obj.remarks = txtremarks.Text
                        obj.Accountcode = txtaccount.Text
                        obj.AddedBy = Session("Userid")
                        retValue = obj.Save
                        hdnvendorid.Value = retValue
                        Session.Add("vendorid", retValue)
                        If retValue >= 0 Then
                            lblmessage.Text = REC_ADDED
                        Else
                            lblmessage.Text = REC_EXISTS
                        End If

                    ElseIf Request.QueryString("flg") = 2 Then
                        Session("vehiclebranchid") = ddlbranch.SelectedItem.Value
                        obj.vendorid = Request.QueryString("id")
                        obj.branchid = ddlbranch.SelectedItem.Value
                        obj.vendorname = txtvendor.Text
                        obj.addr1 = txtaddr1.Text
                        obj.addr2 = txtaddr2.Text
                        obj.phone = txtphone.Text
                        obj.ext = txtext.Text
                        obj.mobile = txtmobile.Text
                        obj.fax = txtfax.Text
                        obj.contactperson1 = txtcperson1.Text
                        obj.contactperson2 = txtcperson2.Text
                        obj.remarks = txtremarks.Text
                        obj.Accountcode = txtaccount.Text
                        obj.ModifiedBy = Session("Userid")
                        retValue = obj.Edit
                        If retValue >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        Else
                            lblmessage.Text = REC_EXISTS
                        End If

                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If retValue >= 0 Then
                    If CType(sender, HtmlInputButton).ID.ToString.ToLower.Trim = "lbexit" Then
                        Page.ClientScript.RegisterStartupScript _
                        (Me.GetType(), "alert", "refreshparent();", True)
                        Session("statuspre") = "True"
                        'lbexit.Attributes.Add("onclick", " return refreshparent();")
                    End If
                End If
                objcommon.Dispose()
            End Try
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Session("vehiclebranchid") = ddlbranch.SelectedItem.Value
        End Sub
    End Class

End Namespace
