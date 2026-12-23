
Imports System.Text


Namespace BASS

    Public Class edittechCompany
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dval As Integer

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
            Master.Page.Title = " Edit Technical Company Details"
            Dim retval As Integer
            Try
                txttechCompanycode.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    'bindzonename()

                    bindcity()
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("techCompany.aspx")


                    If retval > 0 Then
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        Me.txtaddress.Attributes.Add("onKeyUp", "textareaValidation(' " & txtaddress.ClientID & "',250);")
                        Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding Technical Co. Information"
                                lblmodifiedby.Text = "Added by"
                                lblmodifiedon.Text = "Added on"
                                'Mdifying existing record
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are modifying Technical Co. Information"
                                lblmodifiedby.Text = "Modified  by"
                                lblmodifiedon.Text = "Modified On"
                                Call GetValues()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.techCompany
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.techcompanycollection
            obj.WhereClause = " where techCompanyid = " & Request.QueryString("id")
            itm = obj.GettechCompany
            txttechCompanycode.Text = itm(0).techCompanycode
            txttechCompanyname.Text = itm(0).techCompanyname
            txtaddress.Text = itm(0).address
            ddlcityname.Items.FindByValue(itm(0).cityid).Selected = True
            txtpincode.Text = itm(0).pincode
            txttelephone.Text = itm(0).telephone
            txtfaxno.Text = itm(0).faxno
            txtemailid.Text = itm(0).emailid
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing

        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjtechCompany As New BrinksArya.BusinessLogicLayer.techCompany
            Try
                If Page.IsValid = True Then
                    Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                    ObjtechCompany.techCompanyid = Request.QueryString("id")
                    ObjtechCompany.techCompanycode = txttechCompanycode.Text
                    ObjtechCompany.techCompanyname = txttechCompanyname.Text
                    ObjtechCompany.address = txtaddress.Text
                    ObjtechCompany.cityid = ddlcityname.SelectedValue.ToString
                    ObjtechCompany.pincode = txtpincode.Text
                    ObjtechCompany.telephone = txttelephone.Text
                    ObjtechCompany.faxno = txtfaxno.Text
                    ObjtechCompany.emailid = txtemailid.Text
                    'ObjtechCompany.contactperson = txtcontactperson.Text
                    ObjtechCompany.remarks = txtremarks.Text
                    ObjtechCompany.AddedBy = Session("UserId")
                    ObjtechCompany.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjtechCompany.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjtechCompany.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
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
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("techCompany.aspx")
                        End If
                    End If
                End If
                ObjtechCompany.Dispose()
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('techCompany.aspx');")
            End If
        End Sub

        Private Sub bindcity()
            Dim strQuery As New StringBuilder
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
            ObjCommon.Dispose()
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
			Server.Transfer("../../../Blankpage.aspx")
           ' Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
