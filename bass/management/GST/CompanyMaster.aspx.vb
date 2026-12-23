 Imports System.Data.SqlClient
Imports System.Text


Namespace BASS


    Public Class ComapnyMaster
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



        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim RetVal As Integer
            Master.Page.Title = " Edit Company State Details"
            Try
                'txtcustname.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    '     RetVal = BassMst.GetPermission("CompanyMaster.aspx")



                    ' Adding new record
                    ' txtmodifiedby.Text = Session("UserName")
                    '  txtmodifiedon.Text = Now
                    'bindzonename()
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    ' BindBranch()
                    'ddlbranchname.ClearSelection()
                    'ddlbranchname.Items.FindByValue(Session("branchid")).Selected = True

                    bindstate()
                    '      If RetVal > 0 Then
                    ' Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                    If Editflg = "1" Or Editflg = "3" Then
                        ' If (RetVal And 2) / 2 Then
                        lbltitle.Text = "You are adding Company State Information"
                        'lblmodifiedby.Text = "Added by"
                        '   lblmodifiedon.Text = "Added on"
                        'viewflag = True
                        '  E'lse
                        viewflag = False
                        '  End If
                        'Mdifying existing record
                    ElseIf Editflg = "2" Then
                        ' If (RetVal And 4) / 4 Then
                        lbltitle.Text = "You are modifying Company State Information"
                        Call GetValues()
                        'viewflag = True
                        ' Else
                        ' viewflag = False
                        'End If
                    End If
                End If
                '   End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally

                'If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            Me.ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        End Sub 'OnLoad
        'Private Function BindBranch()
        '    Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        '        objbranch.WhereClause = session("BRANCH_IDS")
        '        ddlbranchname.DataSource = objbranch.Getbranch(True)
        '        ddlbranchname.DataBind()
        '        objbranch.Dispose()


        'End Function

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.CompanyGST
            ' Dim itm As New BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection

            'obj.WhereClause = " where companyid = " & Request.QueryString("id") & " and stateid=" & Request.QueryString("stateid") & ""
            Dim dt As New DataTable
            dt = obj.GetselectedData(Request.QueryString("companyid"), Request.QueryString("Stateid"))

            If dt.Rows.Count > 0 Then
                ddlstatename.SelectedValue = dt.Rows(0)("stateid")
                txtpan.Text = dt.Rows(0)("PAN")
                txtgstin.Text = dt.Rows(0)("GSTIN")
                txtbank.Text = dt.Rows(0)("AccountNo")
                txtgstrating.Text = dt.Rows(0)("GSTComplianceRating")
                txtaddress.Text = dt.Rows(0)("Address")
                txtbankname.Text = dt.Rows(0)("BankName")
                txtbankaddress.Text = dt.Rows(0)("BankAddress")
                txtifsccode.Text = dt.Rows(0)("IFSCCode")
            Else
                txtpan.Text = ""
                txtgstin.Text = ""
                txtbank.Text = ""
                txtgstrating.Text = ""
                txtaddress.Text = ""
                txtbankname.Text = ""
                txtbankaddress.Text = ""
                txtifsccode.Text = ""
            End If
            'ddlbranchname.ClearSelection()
            'If Not ddlbranchname.Items.FindByValue(itm(0).branchid) Is Nothing Then
            '    ddlbranchname.Items.FindByValue(itm(0).branchid).Selected = True
            'End If

            'drpcustname.Text = itm(0).billtocustomer
            'txtaddress.Text = itm(0).address
            'ddlstatename.Items.FindByValue(itm(0).cityid).Selected = True

            'txtpincode.Text = itm(0).pincode
            'txttelephone.Text = itm(0).phone
            'txtmobileno.Text = itm(0).mobile
            'txtfaxno.Text = itm(0).fax
            'txtremarks.Text = itm(0).remarks
            obj.Dispose()
            '   itm = Nothing
            '

        End Sub
        Private Sub GetstateValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.CompanyGST
            ' Dim itm As New BrinksArya.BusinessLogicLayer.Collections.BiilToCustomerCollection

            'obj.WhereClause = " where companyid = " & Request.QueryString("id") & " and stateid=" & Request.QueryString("stateid") & ""
            Dim dt As New DataTable
            dt = obj.GetselectedstateData(drpcustname.SelectedItem.Text, ddlstatename.SelectedValue)

            If dt.Rows.Count > 0 Then
                '  ddlstatename.SelectedValue = dt.Rows(0)("stateid")
                txtpan.Text = dt.Rows(0)("PAN")
                txtgstin.Text = dt.Rows(0)("GSTIN")
                txtbank.Text = dt.Rows(0)("AccountNo")
                txtgstrating.Text = dt.Rows(0)("GSTComplianceRating")
                txtaddress.Text = dt.Rows(0)("Address")
                txtbankname.Text = dt.Rows(0)("BankName")
                txtbankaddress.Text = dt.Rows(0)("BankAddress")
                txtifsccode.Text = dt.Rows(0)("IFSCCode")
            Else
                txtpan.Text = ""
                txtgstin.Text = ""
                txtbank.Text = ""
                txtgstrating.Text = ""
                txtaddress.Text = ""
                txtbankname.Text = ""
                txtbankaddress.Text = ""
                txtifsccode.Text = ""
            End If
            'ddlbranchname.ClearSelection()
            'If Not ddlbranchname.Items.FindByValue(itm(0).branchid) Is Nothing Then
            '    ddlbranchname.Items.FindByValue(itm(0).branchid).Selected = True
            'End If

            'drpcustname.Text = itm(0).billtocustomer
            'txtaddress.Text = itm(0).address
            'ddlstatename.Items.FindByValue(itm(0).cityid).Selected = True

            'txtpincode.Text = itm(0).pincode
            'txttelephone.Text = itm(0).phone
            'txtmobileno.Text = itm(0).mobile
            'txtfaxno.Text = itm(0).fax
            'txtremarks.Text = itm(0).remarks
            obj.Dispose()
            '   itm = Nothing
            '

        End Sub
        Private Sub bindstate()
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.GSTSate
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ' Objstatename.OrderBy = " Order by statename"

            ddlstatename.DataSource = Objstatename.Getstate()
            ddlstatename.DataBind()

            ' ddlstatename.Dispose()

            drpcustname.DataSource = Objstatename.GetCompany()
            drpcustname.DataBind()
            Objstatename.Dispose()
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
            Dim Obsubmit As New BrinksArya.BusinessLogicLayer.CompanyGST
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common



            Try
                '   If Page.IsValid = True Then
                Obsubmit.statecode = Request.QueryString("Stateid")
                Obsubmit.Companyname = drpcustname.SelectedItem.Text
                Obsubmit.bank = txtbank.Text
                Obsubmit.gstinno = txtgstin.Text
                Obsubmit.address = txtaddress.Text
                Obsubmit.Stateid = ddlstatename.SelectedValue
                Obsubmit.panno = txtpan.Text
                Obsubmit.rating = txtgstrating.Text
                Obsubmit.BankName = txtbankname.Text
                Obsubmit.BankAddress = txtbankaddress.Text
                Obsubmit.IFSCCODE = txtifsccode.Text
                lblmessage.Text = ""
                Obsubmit.companyid = Request.QueryString("CompanyId")
                If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                    dval = Obsubmit.Save
                    If dval >= 0 Then
                        lblmessage.Text = REC_ADDED
                        'objcommon.UpdateBillToCustomerForXml()
                    ElseIf dval = -1 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If
                ElseIf Request.QueryString("flg") = 2 Then
                    dval = Obsubmit.Edit

                    If dval > 0 Then
                        lblmessage.Text = REC_MODIDIED
                        ' objcommon.UpdateBillToCustomerForXml()
                    ElseIf dval = -1 Then
                        lblmessage.Text = "Error while saving"

                    End If
                End If
                ' End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        ' Objcit.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Response.Redirect("CompanyGSTDetails.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then

                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('CompanyGSTDetails.aspx');")
            End If
        End Sub


        Protected Sub ddlstatename_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlstatename.SelectedIndexChanged
            Call GetstateValues()
        End Sub

        Public Sub gstincheck()

            Dim pan As String = txtpan.Text
            Dim char1 As Char = pan.Substring(12, 13)
            Dim statecode As String = "21"
            Dim gstin As String = txtgstin.Text

            ' var char1 = gstin.substring(12, 13);
            ' var statecode = grddept.rows[i].cells[4].getElementsByTagName("input")[0].value
            '  var statecode1 = grddept.rows[i].cells[4].getElementsByTagName("input")[0].value
            Dim sum As Integer = 0

            '   while (statecode) {
            '       sum += statecode % 10;
            '       statecode = Math.floor(statecode / 10);
            '   }
            '   var pan = document.getElementById("lblPannumber1").innerHTML;

            '   var patt1 = /[1-9]/g;
            '   var result = char1.match(patt1);

            '   //  var panPat = /^([24]{2})(['AAFFB7210C']{10})([1-9]{1})(['Z']{1})(7]{1})$/;
            '   var cnt=parseInt(char1)+parseInt(sum);
            '   gstin.match(new RegExp(statecode1 + '|' + pan + '|' + result + '|' + ['Z'] + '|' + cnt, 'gi'));
            '//   var panPat = /([statecode1]{2})([pan]{10})([1-9]{1})([parseInt(char1)+parseInt(sum)]{1})$/;
            '   if (gstin.search(new RegExp(statecode1 + '|' + pan + '|' + result + ['Z'] + cnt, 'gi')) == -1) {
            '       $('#lblErrormsg').text("Invalid GSTIN No Formate at row " + i)
            '       // Obj.focus();
            '       retval = false;
            '       return retval;


        End Sub

        'Protected Sub Validate_GSTIN(sender As Object, e As ServerValidateEventArgs)
        '    If txtgstin.Text.Length = 15 Then


        '        Dim pan As String = txtpan.Text

        '        Dim statecode As String = ddlstatename.SelectedItem.ToString.Substring(ddlstatename.SelectedItem.ToString.Length - 2, 2)
        '        If txtgstin.Text.Substring(0, 2) <> statecode Then
        '            e.IsValid = False
        '            Exit Sub
        '        End If

        '        Dim a As Integer = Val(statecode(0)) + Val(statecode(1))


        '        Dim numbercheck As Boolean
        '        Dim gstin As String = txtgstin.Text



        '        Dim r As New System.Text.RegularExpressions.Regex("^[\w]{3}(p|P|c|C|h|H|f|F|a|A|t|T|b|B|l|L|j|J|g|G)[\w][\d]{4}[\w]$")
        '        Dim checkpan As String = txtgstin.Text.Substring(2, 10)
        '        Dim panvalid As Boolean = r.IsMatch(checkpan) And checkpan = txtpan.Text
        '        If panvalid = False Then
        '            e.IsValid = False
        '            Exit Sub
        '        End If
        '        If (IsNumeric(txtgstin.Text.Substring(12, 1))) And (Val(txtgstin.Text.Substring(12, 1)) + a = txtgstin.Text.Substring(14, 1) And IsNumeric(txtgstin.Text.Substring(13, 1)) = False) Then
        '            numbercheck = True
        '        Else
        '            numbercheck = False
        '        End If
        '        If (panvalid And numbercheck) Then
        '            e.IsValid = True
        '        Else
        '            e.IsValid = False

        '        End If

        '    Else
        '        e.IsValid = False
        '    End If
        'End Sub
    End Class
   
End Namespace
