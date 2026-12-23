Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer

Namespace BASS

    Public Class AgencyUserAllocation
        Inherits System.Web.UI.Page
        Private Viewflag As Boolean = True
        Public _agencyid As Integer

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
                    lbltitle.Text = " You are allocating agency to users"
                    ObjAuthorize.PageName = "AgencyUserAllocation.aspx"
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
                                Call BindAgency()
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
        Sub RegisterCloseScript()
            btnclose.Attributes.Add("onclick", "cancelme('../../default.aspx');")
        End Sub

        Sub BindUser()
            Dim _obj As New User_Branch
            _obj.WhereClause = " WHERE isdeleted = 0"
            Dim _dt As New DataTable
            _dt = _obj.GetUserBind()
            ddlUser.DataSource = _dt
            ddlUser.DataValueField = "userid"
            ddlUser.DataTextField = "username"
            ddlUser.DataBind()
            ddlUser.Items.Insert(0, "--Select--")
            _obj.Dispose()
        End Sub

        Sub BindAgency()
            Dim _objagency As New Agency
            Dim _dt As New DataTable
            _objagency.WhereClause = " where isdeleted = 0 "

            If _agencyid <> 0 Then
                _objagency.WhereClause += " and agencyid != " & _agencyid
                '_agencyid = 0
            End If

            _objagency.OrderBy = " order by agencyname"
            _dt = _objagency.GetAgency()
            cblcheck.DataSource = _dt
            cblcheck.DataValueField = "agencyid"
            cblcheck.DataTextField = "agencyname"
            cblcheck.DataBind()
            'cblcheck.DataSource = _objagency.GetAgency1()
            'cblcheck.DataBind()

            _objagency.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            'Dim ObjCommon As New Common
            Dim ObjVehicle As New User_Branch
            Try
                If Page.IsValid = True Then
                    If ObjCommon.ValidateControl(Page.Validators) = True Then
                        ObjVehicle.UserId = ddlUser.SelectedItem.Value
                        ObjVehicle.AgencyIds = ObjCommon.GetControlValue(cblcheck)
                        ObjVehicle.AddedBy = Session("UserId")
                        If ObjVehicle.SaveAgencyId() >= 0 Then
                            lblmessage.Text = REC_MODIDIED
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

        Protected Sub ddlUser_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlUser.SelectedIndexChanged
            Try
                Dim _objagency As New Agency
                Dim obj As New User_Branch
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                obj.WhereClause = " where userid = " & ddlUser.SelectedItem.Value
                If ddlUser.SelectedItem.Value = "--Select--" Then
                    obj.WhereClause = " where userid = 0"
                    lblAgencyName.Visible = False
                    lblagencyname1.Visible = False
                Else
                    obj.WhereClause = " where userid = " & ddlUser.SelectedItem.Value
                End If
                Dim sql As SqlDataReader = obj.GetAgencyBind()
                Dim sql1 As SqlDataReader = obj.GetAgencyNameBind()
                Dim str As String = ""

                While sql1.Read()
                    'Retrieve agencyid and display agencyname
                    If sql1.Item("agencyname") = "" Then
                        lblagencyname1.Visible = True
                        lblAgencyName.Visible = True
                        lblAgencyName.Text = "Agency not assigned to this user"

                    Else
                        _agencyid = Convert.ToInt32(sql1.Item("agencyid").ToString())
                        lblagencyname1.Visible = True
                        lblAgencyName.Visible = True
                        lblAgencyName.Text = sql1.Item("agencyname").ToString()
                    End If
                End While
                Call BindAgency()

                While sql.Read

                    'Retrieve agencyids and populate checkboxlist
                    If sql.Item("agencyids") = "0" Or sql.Item("agencyids") = "" Then
                        Call BindAgency()
                    Else
                        str = sql.Item("agencyids")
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

