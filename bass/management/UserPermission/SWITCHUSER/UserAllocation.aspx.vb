Imports System.Web
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Data.SqlClient


Namespace BASS

    Public Class UserAllocation
        Inherits System.Web.UI.Page
        Protected WithEvents cblassignuser As System.Web.UI.WebControls.CheckBoxList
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

                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "UserAllocation.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If (RetValue And 1) / 1 Then
                        Call BindSwitch()
                        Call BindUser()
                    Else
                        ViewFlag = False
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub BindSwitch()
            Dim objNet As New BASS.BrinksArya.BusinessLogicLayer.Network
            ddlswitch.DataSource = objNet.Getnetwork(True)
            ddlswitch.DataBind()
        End Sub
        Private Sub BindUser()
            Dim objUser As New User
            objUser.WhereClause = " where userid not in (select userid from V_SwitchUser) and groupid=28"
            cbluser.DataSource = objUser.GetUserType(False)
            cbluser.DataBind()
            status.Value = cbluser.Items.Count
        End Sub
        Private Sub BindAssignedUser(ByVal networkid As Integer)
            Dim objSwitch As New Switch
            objSwitch.WhereClause = " where networkid= " & networkid
            'objSwitch.WhereClause = "  where userid in (select userid from t_customerpermission where networkid=" & networkid & ") and groupid=28"
            dluser.DataSource = objSwitch.GetSwitch(False)
            dluser.DataBind()
        End Sub
        Private Sub bsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles bsubmit.ServerClick
            'Dim sqlparam(3) As SqlParameter
            Dim objSwitch As New Switch
            Dim i As Integer
            Dim str As String = ""
            Dim retValue As Integer
            objSwitch.Networkid = ddlswitch.SelectedItem.Value
            For i = 0 To cbluser.Items.Count - 1
                If (cbluser.Items.Item(i).Selected = True) Then
                    str = str & cbluser.Items.Item(i).Value & ","
                End If
            Next
            objSwitch.Userids = str.Substring(0, str.Length - 1)
            retValue = objSwitch.SaveUser
            If retValue = 0 Then
                lblmessage.Text = REC_ADDED
                Call BindAssignedUser(ddlswitch.SelectedItem.Value)
                Call BindUser()
            ElseIf retValue = 1 Then
                lblmessage.Text = REC_EXISTS
            Else
                lblmessage.Text = CONTACT_ADMIN
            End If
        End Sub

        Private Sub ddlswitch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlswitch.SelectedIndexChanged
            Try
                If Not ddlswitch.SelectedItem.Value.Equals("0") Then
                    panuser.Visible = True
                    Call BindAssignedUser(ddlswitch.SelectedItem.Value)
                Else
                    panuser.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub dluser_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dluser.ItemDataBound
            Dim cmddel As ImageButton
            Select Case e.Item.ItemType
                Case ListItemType.Item
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
                Case ListItemType.AlternatingItem
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")
            End Select
        End Sub

        Private Sub dluser_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dluser.ItemCommand
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            Dim objswitch As New Switch
            Try
                Dim clsid As Integer = dluser.DataKeys(e.Item.ItemIndex)
                objswitch.Clsid = clsid

                If objswitch.Delete >= 0 Then

                End If
                Call BindAssignedUser(ddlswitch.SelectedItem.Value)
                Call BindUser()

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcomm.Dispose()
            End Try
        End Sub
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            Call TrapError(ErrNo, ErrMessage, ErrSource)
            ObjCommon.Dispose()
        End Sub
        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError

    End Class

End Namespace
