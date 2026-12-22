Imports System.Data
Imports System.Data.SqlClient
Imports admin.BrinksArya.BusinessLogicLayer.Collections
Imports System.Collections


Namespace Admin

    Public Class cpwd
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
            Dim objauthorize As New Admin.BrinksArya.BusinessLogicLayer.Authorize
            Dim RetValue As Integer
            Try
                Master.Page.Title = "Changing Password"
                txtuser.Focus()
                If Not Page.IsPostBack Then
                    lbltitle.Text = "You are changing user password"
                    objauthorize.PageName = "cpwd.aspx"
                    objauthorize.UserName = Session("UserName")
                    objauthorize.GroupId = Session("GroupId")
                    RetValue = objauthorize.GetPermission
                    If RetValue <= 0 Then
                        viewFlag = True
                    Else
                        If (RetValue And 1) / 1 Or (RetValue And 2) / 2 Then
                            lbsubmit.Attributes.Add("onclick", "return checkpwd(" & Me.txtopwd.ClientID & "," & Me.txtnpwd.ClientID & "," & Me.txtcpwd.ClientID & ");")
                            txtuser.Text = Session("UserName")
                            txtuser.ReadOnly = True
                            Me.txtopwd.Focus()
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
            Dim RetValue As Integer
            Dim objcommon As New Admin.BrinksArya.BusinessLogicLayer.Common
            'Try
            obj.WhereClause = " where username like '" & txtuser.Text & "' "
            Dim itm As SqlDataReader = obj.GetId()
            While itm.Read
                obj.UserId = itm.Item("userid")
            End While
            obj.password = txtcpwd.Text
            obj.OldPassword = Me.txtopwd.Text
            RetValue = obj.EditPwd()
            If RetValue >= 0 Then
                lblmessage.Text = "<b><i>Password Has Been Sucessfully Changed</i></b>"
                Session.Abandon()
                Response.Redirect("../../../../login.aspx")
            ElseIf RetValue = -3 Then
                lblmessage.Text = "<b><i><font color=red size=2>Your Old Password Is Wrong</font></i></b>"
            ElseIf RetValue = -2 Then
                lblmessage.Text = CONTACT_ADMIN
            ElseIf RetValue = -1 Then
                lblmessage.Text = "<b><i><font color=red size=2>You have already used this password.</font></i></b>"
            End If
            itm.Close()
            itm = Nothing
            obj.Dispose()
            obj = Nothing
            'obj.password = txtcpwd.Text
            'If objcommon.ValidateControl(Page.Validators) = True Then
            '    If obj.EditPwd() >= 0 Then
            '        lblmessage.Text = REC_ADDED
            '    End If
            'End If
            'Catch ex As Exception
            '    Call TrapError(ex)
            'End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
    End Class

End Namespace
