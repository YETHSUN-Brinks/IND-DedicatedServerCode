Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections


Namespace BASS

    Public Class editgroup
        Inherits System.Web.UI.Page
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
            Dim RetValue As Integer
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Try
                txtgroup.Focus()
                Master.Page.Title = "Edit Group Information"
                If Not IsPostBack Then
                    ObjAuthorize.PageName = "groupinfo.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If RetValue <= 0 Then
                        ViewFlag = False
                    Else
                        If (RetValue And 1) / 1 Then
                            If Request.QueryString("flg") = 1 Then
                                If (RetValue And 2) / 2 Then
                                    lbltitle.Text = "You are adding the group details"
                                    txtremarks.MaxLength = Field_Length
                                Else
                                    ViewFlag = False
                                End If
                            ElseIf Request.QueryString("flg") = 2 Then
                                If (RetValue And 4) / 4 Then
                                    lbltitle.Text = "You are editing the group details"
                                    txtremarks.MaxLength = Field_Length
                                    Call GetValues()
                                Else
                                    ViewFlag = False
                                End If
                            End If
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
        Private Sub GetValues()
            Dim obj As New Group1

            obj.WhereClause = " where groupid=" & Request.QueryString("id")
            Dim itm As New GroupCollection
            itm = obj.GetGroupInfo()
            txtgroup.Text = itm(0).groupname
            txtremarks.Text = itm(0).remarks
           
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New Group1

            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            If Page.IsValid = True Then
                Try
                    If Request.QueryString("flg") = 1 Then
                        If objcommon.ValidateControl(Page.Validators) = True Then
                            obj.groupname = txtgroup.Text
                            obj.remarks = txtremarks.Text
                            obj.AddedBy = Session("UserId")
                            If obj.Save >= 0 Then
                                lblmessage.Text = REC_ADDED
                            Else
                                lblmessage.Text = REC_EXISTS
                            End If
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        If objcommon.ValidateControl(Page.Validators) = True Then
                            obj.groupid = Request.QueryString("id")
                            obj.groupname = txtgroup.Text
                            obj.remarks = txtremarks.Text
                            obj.ModifiedBy = Session("UserId")
                            If obj.Edit >= 0 Then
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

    End Class

End Namespace
