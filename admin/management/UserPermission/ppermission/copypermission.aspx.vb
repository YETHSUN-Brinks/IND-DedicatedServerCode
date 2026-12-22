Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya
Imports Admin.BrinksArya.BusinessLogicLayer
Namespace Admin
    Public Class CopyPermission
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
            Dim RetValue As Integer
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Try
                Me.ddlsourcegroup.Focus()
                Master.Page.Title = " Edit Permission"
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "copypermission.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    'RetValue = 15
                    If RetValue >= 0 Then
                        lbltitle.Text = "You are copying permission from one group to another"
                        Call BindSourceGroup()
                        Call BindTargetGroup()
                    Else
                        ViewFlag = False
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub BindSourceGroup()
            Dim Obj As New Admin.BrinksArya.BusinessLogicLayer.Group
            Me.ddlsourcegroup.DataSource = Obj.GetGroup(True)
            Me.ddlsourcegroup.DataBind()
            Obj.Dispose()
        End Sub
        Private Sub BindTargetGroup()
            Dim Obj As New Admin.BrinksArya.BusinessLogicLayer.Group
            Me.ddltargetgroup.DataSource = Obj.GetGroup(True)
            Me.ddltargetgroup.DataBind()
            Obj.Dispose()
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New BrinksArya.BusinessLogicLayer.Group
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            If Page.IsValid = True Then
                Try
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        obj.SourceGroupId = Convert.ToInt32(Me.ddlsourcegroup.SelectedItem.Value)
                        obj.TargetGroupId = Convert.ToInt32(Me.ddltargetgroup.SelectedItem.Value)
                        obj.AddedBy = Session("UserId")
                        dval = obj.CopyPermission()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    If dval >= 0 Then
                        If Request.QueryString("flg") = 3 Then
                            Response.Redirect(str1)
                        Else
                            'Response.Redirect("pageinfo.aspx")
                        End If
                    End If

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
    End Class

End Namespace
