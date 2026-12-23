Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS


    Public Class editusermas
        Inherits System.Web.UI.Page
        Protected WithEvents ddluser As System.Web.UI.WebControls.DropDownList
        Protected WithEvents imgnew As System.Web.UI.HtmlControls.HtmlImage
        Protected WithEvents imgnew1 As System.Web.UI.HtmlControls.HtmlImage
        Private ViewFlag As Boolean = True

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
                Master.Page.Title = " Edit User information"
                If Not IsPostBack Then
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        lbltitle.Text = "You are adding the user details"
                        ObjAuthorize.PageName = "userinfo.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = False
                        Else
                            If (RetVal And 2) / 2 Then
                                lblpwd.Text = "Password" & STAR
                                Call BindGroup()
                                Call bindbranch()
                                Call BindEmployee(-1)
                            Else
                                ViewFlag = False
                            End If
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        lbltitle.Text = "You are editing the user details"
                        ObjAuthorize.PageName = "userinfo.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = False
                        Else
                            If (RetVal And 4) / 4 Then

                                ' lblpwd.Visible = False
                                'txtpwd.Visible = False
                                Call BindGroup()
                                Call bindbranch()
                                Call getValues()

                            Else
                                ViewFlag = False
                            End If
                        End If
                    End If
                    RegisterCloseScript()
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

            ddluser.DataSource = objuser.GetUserType(True)
            ddluser.DataBind()
            objuser.Dispose()
           
        End Sub

        Private Sub BindGroup()
            Dim obj As New User

            ddlgroup.DataSource = obj.GetGroup(True)
            ddlgroup.DataBind()
            obj.Dispose()
            
        End Sub
        Private Sub getValues()
            Dim obj As New User
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common


            obj.WhereClause = " where userid =" & Request.QueryString("id")
            Dim itm As New UserCollection
            itm = obj.GetUserInfo()

            txtuser.Text = itm(0).username

            If Not ddlgroup.Items.FindByValue(itm(0).groupid) Is Nothing Then
                ddlgroup.Items.FindByValue(itm(0).groupid).Selected = True
            End If

            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If
            Call BindEmployee(itm(0).branchid)
            If Not ddlemp.Items.FindByValue(itm(0).empid) Is Nothing Then
                ddlemp.Items.FindByValue(itm(0).empid).Selected = True

            End If
            ddlemp.Enabled = False
            ddlbranch.Enabled = False
            
        End Sub
        Private Sub bindbranch()
            Dim obj As New BrinksArya.BusinessLogicLayer.Branch
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()

        End Sub
        Private Sub BindEmployee(ByVal Branchid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            obj.WhereClause = " where statusid=36 and branchid=" & Branchid
            ddlemp.DataSource = obj.Getbranchemployees(True)
            ddlemp.DataBind()
            obj.Dispose()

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
            If Page.IsValid = True Then
                Try
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        If Request.QueryString("flg") = 1 Then
                            obj.BranchId = ddlbranch.SelectedItem.Value
                            obj.groupid = ddlgroup.SelectedItem.Value
                            obj.EmpId = ddlemp.SelectedItem.Value
                            obj.UserName = txtuser.Text
                            obj.password = txtpwd.Text
                            obj.branchids = ddlbranch.SelectedItem.Value
                            obj.AddedBy = Session("UserId")
                            If obj.Save() >= 0 Then
                                lblmessage.Text = REC_ADDED
                            Else
                                lblmessage.Text = REC_EXISTS
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            obj.UserId = Request.QueryString("id")
                            obj.BranchId = ddlbranch.SelectedItem.Value
                            obj.groupid = ddlgroup.SelectedItem.Value
                            obj.UserName = txtuser.Text
                            obj.password = txtpwd.Text
                            obj.branchids = ddlbranch.SelectedItem.Value
                            obj.AddedBy = Session("UserId")
                            If obj.Edit() >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                            End If
                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                End Try
            End If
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
            BindEmployee(ddlbranch.SelectedItem.Value.Trim)
        End Sub
    End Class

End Namespace
