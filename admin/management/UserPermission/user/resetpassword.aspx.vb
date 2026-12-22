Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports admin.BrinksArya.BusinessLogicLayer.Collections

Namespace admin
    Public Class resetpassword
        Inherits System.Web.UI.Page
        Protected WithEvents ddluser As System.Web.UI.WebControls.DropDownList
        Protected WithEvents imgnew As System.Web.UI.HtmlControls.HtmlImage
        Protected WithEvents imgnew1 As System.Web.UI.HtmlControls.HtmlImage
        Private ViewFlag As Boolean = True
        Private UpdateFlag As Boolean = True

        Public ReadOnly Select_Validation As String = "<b><i><font color=red size=2>Please Select atleast 1 User Acesess</font></i></b>"

        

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
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim RetVal As Integer
            Try
                Master.Page.Title = " Reset password"

                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "resetpassword.aspx"
                    ObjAuthorize.GroupId = Session("GroupId")
                    ObjAuthorize.UserName = Session("UserName")
                    RetVal = ObjAuthorize.GetPermission
                    If RetVal <= 0 Then
                        ViewFlag = False
                    Else
                        If (RetVal And 2) / 2 Then
                            Call bindbranch()
                            Call BindUser(-1)
                        Else
                            ViewFlag = False
                        End If
                    End If

                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag = False Then
                    Server.Transfer("../../../Blankpage.aspx")
                End If
            End Try
        End Sub
        Private Sub BindUser()
            Dim objuser As New User
            objuser.OrderBy = " Order by groupname"
            ddluser.DataSource = objuser.GetUserType(True)
            ddluser.DataBind()
            objuser.Dispose()
        End Sub

        Private Sub bindbranch()
            Dim obj As New BrinksArya.BusinessLogicLayer.Branch
            obj.WhereClause = " where branchid in ( " & Session("branchids") & ")"
            obj.OrderBy = " Order by branchname"
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()
        End Sub
        Private Sub BindUser(ByVal Branchid As Integer)
            Dim objuser As New User
            objuser.WhereClause = " where branchid= " & Branchid
            objuser.OrderBy = " order by username"
            ddlemp.DataSource = objuser.GetUserType(True)
            ddlemp.DataBind()
            objuser.Dispose()
        End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('UserInfo.aspx');")
            End If

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New User
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim retValue As Integer

            Try
                obj.UserId = ddlemp.SelectedItem.Value
                obj.password = txtcpwd.Text
                retValue = obj.ResetPwd
                If retValue >= 0 Then
                    lblmessage.Text = REC_MODIDIED
                ElseIf retValue = -1 Then
                    lblmessage.Text = REC_EXISTS
                ElseIf retValue = -2 Then
                    lblmessage.Text = CONTACT_ADMIN
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try

        End Sub

       
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            BindUser(ddlbranch.SelectedItem.Value.Trim)
        End Sub

        Protected Sub btnclose_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnclose.ServerClick
            Response.Redirect("~/default.aspx")
        End Sub
    End Class

End Namespace
