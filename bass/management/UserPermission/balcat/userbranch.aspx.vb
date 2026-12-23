'===========================================================================
' This file was modified as part of an ASP.NET 2.0 Web project conversion.
' The class name was changed and the class modified to inherit from the abstract base class 
' in file 'App_Code\Migrated\management\userpermission\balcat\Stub_userbranch_aspx_vb.vb'.
' During runtime, this allows other classes in your web application to bind and access 
' the code-behind page using the abstract base class.
' The associated content page 'management\userpermission\balcat\userbranch.aspx' was also modified to refer to the new class name.
' For more information on this code pattern, please refer to http://go.microsoft.com/fwlink/?LinkId=46995 
'===========================================================================
Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient


Namespace BASS

    'Public Class userbranch
    Public Class userbranch
        Inherits System.Web.UI.Page
        Private Viewflag As Boolean = True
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
                Master.Page.Title = "User detail"
                If Not Page.IsPostBack Then
                    lbltitle.Text = " You are editing the User details"
                    ObjAuthorize.PageName = "userbranch.aspx"
                    ObjAuthorize.GroupId = Session("GroupId")
                    ObjAuthorize.UserName = Session("UserName")
                    RetVal = ObjAuthorize.GetPermission
                    If RetVal <= 0 Then
                        Viewflag = False
                    Else
                        If (RetVal And 1) / 1 Then
                            Session("IsAddAllowed") = (RetVal And 2) / 2
                            Session("IsEditAllowed") = (RetVal And 4) / 4
                            Session("IsDeleteAllowed") = (RetVal And 8) / 8

                            If Request.QueryString("flg") = 3 Then

                                If (RetVal And 2) / 2 Then
                                    str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                                    str1 = str.Substring(3)
                                    Viewflag = True
                                Else
                                    Viewflag = False
                                End If
                            End If
                                RegisterCloseScript()


                                If (RetVal And 4) / 4 Then
                                    Call BindUser()
                                    Call BindBranch()
                                    ' Call GetValues()
                                Viewflag = True
                            Else
                                Viewflag = False
                            End If
                        End If


                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If Viewflag =False Then
                    Server.Transfer("../../../Blankpage.aspx")
                End If
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & Request.QueryString("su") & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('../../../default.aspx');")
            End If
        End Sub
        Sub BindUser()
            Dim obj As New User_Branch
            ddluser.DataSource = obj.GetUser(True)
            ddluser.DataBind()
            obj.Dispose()
        End Sub
        Sub BindBranch()
            Dim objbranch As New BrinksArya.BusinessLogicLayer.Branch
            ' objbranch.WhereClause = session("BRANCH_IDS")
            cblcheck.DataSource = objbranch.Getbranch()
            cblcheck.DataBind()
            objbranch.Dispose()
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ObjVehicle As New User_Branch
            Try
                If Page.IsValid = True Then
                    If ObjCommon.ValidateControl(Page.Validators) = True Then
                        ObjVehicle.UserId = ddluser.SelectedItem.Value
                        ObjVehicle.branchids = ObjCommon.GetControlValue(cblcheck)
                        ObjVehicle.AddedBy = Session("UserId")
                        If ObjVehicle.Save() >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub ddluser_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluser.SelectedIndexChanged
            Try
                Dim obj As New User_Branch
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                obj.WhereClause = " where userid = " & ddluser.SelectedItem.Value
                Dim sql As SqlDataReader = obj.GetUserDtl
                Dim str As String = ""
                Call BindBranch()
                While sql.Read
                    str = sql.Item("branchids")
                    'cblcheck.Items(str).Selected = True
                    objcommon.SelectItemInCheckBoxList(cblcheck, str)
                End While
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
    End Class

End Namespace
