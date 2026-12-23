Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls


Namespace BASS
    Public Class GST_EditBillToCustomer
        Inherits System.Web.UI.Page
#Region " Web Form Designer Generated Code "
        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Private Editflg As String
        Private viewflag As Boolean = True



        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub
#End Region


        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim RetVal As Integer
            Master.Page.Title = " Edit Billing customer Details"
            Try
                txtcustname.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                ''  txtcustname.Text = IIf(Request.QueryString("CustomerName") Is Nothing, "", Request.QueryString("CustomerName"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("GST_BillToCustomer.aspx")



                    ' Adding new record
                    ' txtmodifiedby.Text = Session("UserName")
                    ' txtmodifiedon.Text = Now
                    'bindzonename()
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    '' submit()
                    'BindBranch()
                    'ddlbranchname.ClearSelection()
                    'ddlbranchname.Items.FindByValue(Session("branchid")).Selected = True

                    customerName()
                    customerName1()
                    If RetVal > 0 Then
                        'Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Editflg = "1" Or Editflg = "3" Then
                            'If Convert.ToString(Session("CustomerName")) <> "" Then
                            '    txtcustname.Text = Session("CustomerName")
                            'End If
                            '  txtcustname.ReadOnly = True
                            If (RetVal And 2) / 2 Then
                                '      lbltitle.Text = "You are adding Billing Customer Information"
                                '    lblmodifiedby.Text = "Added by"
                                '   lblmodifiedon.Text = "Added on"
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            '' txtcustname.ReadOnly = True
                            If (RetVal And 4) / 4 Then
                                '   lbltitle.Text = "You are modifying Billing Customer Information"

                                Call GetValues()
                                rvcustname.Enabled = False
                                txtcustname.Enabled = False
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally

                If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.GST_BilltoCust
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.GST_BiilToCustomerCollection

            obj.WhereClause = " where BilltoCustId = " & Request.QueryString("id")
            itm = obj.GETCustomer(False)

            'ddlbranchname.ClearSelection()
            'If Not ddlbranchname.Items.FindByValue(itm(0).branchid) Is Nothing Then
            '    ddlbranchname.Items.FindByValue(itm(0).branchid).Selected = True
            'End If


            txtcustname.SelectedItem.Text = itm(0).billtocustomer
            txtcustaddress.Text = itm(0).address
            ddlStateName.Items.FindByValue(itm(0).StateID).Selected = True

            txtGSTIN.Text = itm(0).GSTIN
            txtPAN.Text = itm(0).PAN
            txtbankdetails.Text = itm(0).BANKDetails
            rdlYesNo.Text = itm(0).GSTRegister
            hdnCustID.Value = itm(0).billtocustomerid
            txtAccNo.Text = itm(0).AccountNo
            txtBankName.Text = itm(0).BankName
            txtIFSCCd.Text = itm(0).IFSCCd

            obj.Dispose()
            itm = Nothing


        End Sub

        Private Sub customerName()
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.GST_BilltoCust

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objstatename.orderby = " Order by statename"
            ddlStateName.DataSource = Objstatename.GetCitstate(True) 'Objcityname.Getcity(True)
            ddlStateName.DataBind()
            Objstatename.Dispose()
            ObjCommon.Dispose()
        End Sub
        Private Sub customerName1()
            Dim Objstatename As New BASS.BrinksArya.BusinessLogicLayer.GST_BilltoCust

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objstatename.orderby = " Order by statename"
            txtcustname.DataSource = Objstatename.GetCustomerName(True) 'Objcityname.Getcity(True)
            txtcustname.DataBind()
            Objstatename.Dispose()
            ObjCommon.Dispose()
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Dim dVal As Integer
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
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
            Dim Objcit As New BrinksArya.BusinessLogicLayer.GST_BilltoCust
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common



            Try
                ' submit()
                If Page.IsValid = True Then

                    If txtGSTIN.Text.Length >= 15 And txtGSTIN.Text.Length <= 15 Then
                        Dim gstin As String = txtGSTIN.Text
                        Dim char1 As String = gstin.Substring(12, gstin.Length - 14)
                        If Char.IsDigit(char1.Chars(char1.Length - 1)) = True Then


                        Else
                            Page.ClientScript.RegisterStartupScript(Me.[GetType](), "myalert", "alert('14th position must be digit');", True)
                            Exit Sub

                        End If
                        Dim statecode As Int16 = ddlStateName.SelectedItem.Text.ToString.Split("-")(1)
                        Dim statecode1 As Int16 = ddlStateName.SelectedItem.Text.ToString.Split("-")(1)
                        Dim sum As Int16 = 0
                        While (statecode)
                            sum += statecode Mod 10
                            statecode = Math.Floor(statecode / 10)
                        End While
                        Dim pan As String = txtPAN.Text
                        If gstin.Substring(0, 2) <> statecode1 Or gstin.Substring(2, gstin.Length - 5) <> pan Or gstin.Substring(12, gstin.Length - 14) <> char1 Or gstin.Substring(13, gstin.Length - 14) <> "Z" Or gstin.Substring(14, gstin.Length - 14) <> (CType(char1, Int16) + (sum)) Then
                            Requiredfieldvalidator7.Text = "Invalid GSTIN"

                            Page.ClientScript.RegisterStartupScript(Me.[GetType](), "myalert", "alert('Invalid Gstin');", True)
                            Exit Sub
                        End If

                    Else

                        Page.ClientScript.RegisterStartupScript(Me.[GetType](), "myalert", "alert('Gstin Number should be 15 digit');", True)
                        Exit Sub
                    End If




                    Objcit.billtocustomerid = Request.QueryString("id")

                    Objcit.billtocustomer = txtcustname.SelectedItem.Text
                    Objcit.Address = Me.txtcustaddress.Text
                    Objcit.GSTIN = txtGSTIN.Text
                    Objcit.StateName = ddlStateName.SelectedItem.Text.ToString()
                    Objcit.StateID = ddlStateName.SelectedValue
                    Objcit.PAN = txtPAN.Text
                    Objcit.BANKDetails = txtbankdetails.Text
                    Objcit.GSTRegister = rdlYesNo.Text
                    'objcit.contactperson = txtcontactperson.Text
                    Objcit.BankName = txtBankName.Text
                    Objcit.IFSCCd = txtIFSCCd.Text
                    Objcit.AccountNo = txtAccNo.Text
                    Objcit.AddedBy = Session("UserId")
                    Objcit.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    'Request.QueryString("flg") = 1
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then


                        dVal = Objcit.Save
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                            objcommon.UpdateBillToCustomerForXml()
                            ' Session("CustomerName") = Nothing
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Objcit.Edit

                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            objcommon.UpdateBillToCustomerForXml()

                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        Objcit.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                            'Session("CustomerName") = Nothing
                        Else
                            Server.Transfer("GST_BillToCustomer.aspx")
                            'Session("CustomerName") = Nothing
                        End If
                        'Session("CustomerName") = Nothing
                    End If
                End If
            End Try

        End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then

                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else

                btnclose.Attributes.Add("onclick", "cancelme('GST_BillToCustomer.aspx');")

            End If
        End Sub
        'Private Sub btnclose_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnclose.ServerClick
        '    Session("CustomerName") = ""
        'End Sub
    End Class
End Namespace

