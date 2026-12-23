Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports System.Collections
Imports System.DirectoryServices.AccountManagement
Imports System.Web.Hosting


Namespace BASS
    Public Class changepass
        Inherits System.Web.UI.Page
        Private viewFlag As Boolean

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
            Dim objauthorize As New BASS.BrinksArya.BusinessLogicLayer.Authorize
            Dim RetValue As Integer
            Dim UserId, Flg, Remind As Integer
            Try
                txtuser.Focus()
                If Not Page.IsPostBack Then
                    'lbltitle.Text = "You are changing user password"
                    objauthorize.PageName = "cpwd.aspx"
                    objauthorize.UserName = Session("UserName")
                    objauthorize.GroupId = Session("GroupId")
                    'RetValue = objauthorize.GetPermission
                    If Request.QueryString("GADflag") = "1" Then 'Commented On 13 March 2018
					'If Request.QueryString("flg") = "1" Then
                        Remind = Request.QueryString("remind")
                        txtcpwd.MaxLength = 14
                        txtnpwd.MaxLength = 14

                        RegularExpressionValidator2n.Enabled = True
                        RegularExpressionValidator2n.EnableClientScript = True
                        RegularExpressionValidator4.Enabled = True
                        RegularExpressionValidator4.EnableClientScript = True
                        BulletedList1.Visible = True

                        regularexppass.Enabled = False
                        regularexppass.EnableClientScript = False
                        RegularExpressionValidator1c.Enabled = False
                        RegularExpressionValidator1c.EnableClientScript = False
                        blist.Visible = False

                        If Remind <= 0 Then
                            Me.cancelno.Visible = False

                        Else
                            Me.cancelno.Visible = True
                        End If

                    Else
                        txtcpwd.MaxLength = 8
                        txtnpwd.MaxLength = 8
                        RegularExpressionValidator1c.Enabled = True
                        RegularExpressionValidator1c.EnableClientScript = True
                        regularexppass.Enabled = True
                        regularexppass.EnableClientScript = True
                        blist.Visible = True

                        RegularExpressionValidator4.Enabled = False
                        RegularExpressionValidator4.EnableClientScript = False
                        RegularExpressionValidator2n.Enabled = False
                        RegularExpressionValidator2n.EnableClientScript = False
                        BulletedList1.Visible = False


                    End If


                    RetValue = 15
                    If RetValue <= 0 Then
                        viewFlag = True
                    Else
                        If (RetValue And 1) / 1 Or (RetValue And 2) / 2 Then
                            'lbsubmit.Attributes.Add("onclick", "return checkpwd();")
                            txtuser.Text = Request.QueryString("uname")
                            txtuser.ReadOnly = True
                            Me.txtopwd.Focus()
                            UserId = Request.QueryString("uid")
                            Flg = Request.QueryString("flg")
                            If Flg = 1 Then
                                Remind = Request.QueryString("remind")
                                Me.lblwaring.Text = "Your password will be expired in next " & Remind & " days"
                                Me.lbsubmit.Value = "Change Password"
                                Me.cancelno.Value = "Change Later"
                                'Me.cancelno.Attributes.Add("OnClick", "cancelme('default.aspx'," & Flg & ");")
                            ElseIf Flg = 2 Then
                                Me.lbsubmit.Value = "Submit"
                                Me.cancelno.Value = "Cancel"
                                'Me.cancelno.Attributes.Add("OnClick", "cancelme('login.aspx'," & Flg & ");")
                            End If
                            lbsubmit.Attributes.Add("onclick", "return checkpwd();")

                        Else
                            viewFlag = True
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If viewFlag Then Server.Transfer("../Blankpage.aspx")
            End Try
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New User
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Dim GADFlg As Integer = Request.QueryString("GADflag") 'Commented On 13 March 2018
			'Dim GADFlg As Integer = Request.QueryString("flg")
			
            'Try
            obj.UserId = Request.QueryString("uid")
            obj.password = txtcpwd.Text
            obj.OldPassword = Me.txtopwd.Text
            If objcommon.ValidateControl(Page.Validators) = True Then
                If GADFlg = 1 Then

                    Try
                        Using (HostingEnvironment.Impersonate())

                            Dim pc As New PrincipalContext(ContextType.Domain, "apac.brinksgbl.com")
                            Dim principal As UserPrincipal
                            principal = UserPrincipal.FindByIdentity(pc, Session("UserName"))

                            'principal.SetPassword(txtcpwd.Text.ToString())
                            principal.ChangePassword(Me.txtopwd.Text.ToString(), Me.txtcpwd.Text.ToString())
                            principal.Save()
                            lblmessage.Text = "<b><i>Password has changed successfully</i></b>"
                            Session.Abandon()
                            Server.Transfer("../login.aspx", True)

                        End Using

                    Catch ex As Exception


                        lblmessage.Text = ex.Message.ToString()


                    End Try



                Else
                    RetValue = obj.EditPwd()
                    If RetValue >= 0 Then
                        lblmessage.Text = "<b><i>Password has changed successfully</i></b>"
                        Session.Abandon()
                        Server.Transfer("../login.aspx", True)
                    ElseIf RetValue = -3 Then
                        lblmessage.Text = "<b><i><font color=red size=2>Your Old Password is Wrong</font></i></b>"
                    ElseIf RetValue = -2 Then
                        lblmessage.Text = CONTACT_ADMIN
                    ElseIf RetValue = -1 Then
                        lblmessage.Text = "<b><i><font color=red size=2>You have already used this password.</font></i></b>"
                    End If

                End If
            End If
            'Catch ex As Exception
            'Call TrapError(ex)
            'End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect("ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect("ErrMessage.aspx")
            traperror.Dispose()
        End Sub

        Protected Sub cancelno_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles cancelno.ServerClick
            If Request.QueryString("flg") = 1 Then
                FormsAuthentication.RedirectFromLoginPage(Request.QueryString("uname"), False)
            ElseIf Request.QueryString("flg") = 2 Then
                Session.Abandon()
                Response.Redirect("../login.aspx")
            End If

        End Sub
    End Class

End Namespace
