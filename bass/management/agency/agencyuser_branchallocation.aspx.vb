Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer

Namespace BASS


    Public Class agencyuser_branchallocation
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
                Master.Page.Title = "Agency Branch detail"
                If Not Page.IsPostBack Then
                    'lbltitle.Text = " You are editing the User details"
                    ObjAuthorize.PageName = "agencybranchallocation.aspx"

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
                                Call BindAgency()
                                Call BindAgencyEmp()
                                Call BindBranch()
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
                If Viewflag = False Then
                    Server.Transfer("../../../Blankpage.aspx")
                End If
            End Try

        End Sub
        Sub BindAgencyEmp()
            Dim _obj As New Agency
            '_obj.WhereClause = " WHERE isdeleted = 0 "
            If ddlAgency.SelectedItem.Value > 0 Then
                _obj.WhereClause += " WHERE agencyid = " & ddlAgency.SelectedItem.Value
            End If
            Dim _dt As New DataTable
            _dt = _obj.GetAgencyEmp()

            ddluser.DataSource = _dt

            ddluser.DataValueField = "employeeid"
            ddluser.DataTextField = "employeename"
            ddluser.DataBind()
            ddluser.Items.Insert(0, New ListItem("--Select--", 0))

            _obj.Dispose()
        End Sub
        Sub BindAgency()
            Dim _obj As New Agency
            _obj.WhereClause = " WHERE isdeleted = 0 "
            Dim _dt As New DataTable
            _dt = _obj.GetAgency()

            ddlAgency.DataSource = _dt

            ddlAgency.DataValueField = "agencyid"
            ddlAgency.DataTextField = "agencyname"
            ddlAgency.DataBind()
            ddlAgency.Items.Insert(0, New ListItem("--Select--", 0))

            _obj.Dispose()
        End Sub

        Sub BindBranch()
            Dim objbranch As New BrinksArya.BusinessLogicLayer.Branch
            'Dim _id As Integer
            'If ddlAgency.SelectedIndex = 0 Or ddlAgency.SelectedIndex = 1 Then
            '    objbranch.WhereClause = ""
            'Else
            '    objbranch.WhereClause = " where agencyid=" & ddlAgency.SelectedItem.Value
            'End If
            'objbranch.WhereClause = " where agencyid=" & ddlAgency.SelectedItem.Value
            objbranch.OrderBy = " order by branchname"
            cblcheck.DataSource = objbranch.GetAgencybranch()
            cblcheck.DataBind()
            objbranch.Dispose()
        End Sub
        Sub RegisterCloseScript()

            btnclose.Attributes.Add("onclick", "cancelme('../../default.aspx');")
            'End If
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ObjAgencyUser As New User_Branch
            Try
                If Page.IsValid = True Then
                    If ObjCommon.ValidateControl(Page.Validators) = True Then
                        ObjAgencyUser.AgencyUserId = ddluser.SelectedItem.Value
                        ObjAgencyUser.branchids = ObjCommon.GetControlValue(cblcheck)
                        ObjAgencyUser.AddedBy = Session("UserId")
                        If ObjAgencyUser.InsertAgencyUserBranch() >= 0 Then
                            lblmessage.Text = REC_ADDED
                        Else
                            lblmessage.Text = REC_NOTMODIDIED
                        End If
                    End If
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

        Protected Sub ddlAgency_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAgency.SelectedIndexChanged
            Call BindAgencyEmp()
            cblcheck.ClearSelection()
        End Sub

        Protected Sub ddluser_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddluser.SelectedIndexChanged
            Try
                Dim obj As New User_Branch
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                If ddlAgency.SelectedItem.Value > 0 Then
                    obj.WhereClause = " where employeeid = " & ddluser.SelectedItem.Value
                Else
                    obj.WhereClause = " where employeeid = 0"
                End If
                Dim sql As SqlDataReader = obj.GetAgencyUser()
                Dim str As Integer
                Call BindBranch()
                While sql.Read
                    If sql.Item("branchid") = 0 Then
                        Call BindBranch()
                    Else
                        str = sql.Item("branchid")
                        'cblcheck.Items(str).Selected = True
                        objcommon.SelectItemInCheckBoxList(cblcheck, str)
                    End If

                End While
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
    End Class

End Namespace
