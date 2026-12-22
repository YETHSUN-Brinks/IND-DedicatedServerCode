Imports System.Data.SqlClient
Imports Admin.GlobalValues
Imports Admin

Namespace BASS
    Public Class ComplainceReportNew


        Inherits System.Web.UI.Page

        Private viewflag As Boolean = True
        Private countflg As String
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents ckshift1 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents ckshift2 As System.Web.UI.WebControls.CheckBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            If Not Page.IsPostBack Then
                Dim retval As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
                Try
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPAdminMain = Me.Master
                        ObjAuthorize.PageName = "UsersPermission.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        retval = ObjAuthorize.GetPermission

                        If retval > 0 Then
                            lbltitle.Text = "Select Criteria to view the Compliance report"
                            txtdays.Text = 0
                            txtfromdate.Text = objcommon.getBritishFormatDate(DateTime.Now.Date)
                            txttodate.Text = objcommon.getBritishFormatDate(DateTime.Now.Date)
                            Call BindInterface()

                            viewflag = True
                        Else
                            viewflag = False
                        End If
                    End If
                Catch er As Exception

                Finally
                    If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
                End Try
            End If
        End Sub

        Private Sub BindInterface()
            Dim Obj As New Admin.BrinksArya.BusinessLogicLayer.Interface1
            Me.ddlinterface.DataSource = Obj.GetInterface(False)
            Me.ddlinterface.DataBind()
            Me.ddlinterface.Items.Insert(0, New ListItem("All", 0))
            Obj.Dispose()
        End Sub

        Protected Sub rdbactiveuser_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbactiveuser.CheckedChanged


        End Sub

        Protected Sub btnsubmit_Click(sender As Object, e As System.EventArgs) Handles btnsubmit.Click

            If rdbactiveuser.Checked Then

                Server.Transfer("viewActiveUser.aspx?interfaceid=" + ddlinterface.SelectedValue + "&interfacename=" + ddlinterface.SelectedItem.Text + "&fromdate=" + txtfromdate.Text + "&todate=" + txttodate.Text)

            ElseIf rdbgroppermision.Checked Then

                Server.Transfer("viewGroupPermission.aspx?interfaceid=" + ddlinterface.SelectedValue + "&interfacename=" + ddlinterface.SelectedItem.Text + "&fromdate=" + txtfromdate.Text + "&todate=" + txttodate.Text)

            ElseIf rdbdeleteaccount.Checked Then

                Server.Transfer("ViewDeletedUsers.aspx?interfaceid=" + ddlinterface.SelectedValue + "&interfacename=" + ddlinterface.SelectedItem.Text + "&fromdate=" + txtfromdate.Text + "&todate=" + txttodate.Text)

            ElseIf rdbdormat.Checked Then

                Server.Transfer("ViewDormantAccount.aspx?interfaceid=" + ddlinterface.SelectedValue + "&interfacename=" + ddlinterface.SelectedItem.Text + "&fromdate=" + txtfromdate.Text + "&todate=" + txttodate.Text + "&day=" + txtdays.Text)

            ElseIf rdbadminaccount.Checked Then

                Server.Transfer("ViewAdminAccount.aspx?interfaceid=" + ddlinterface.SelectedValue + "&interfacename=" + ddlinterface.SelectedItem.Text + "&fromdate=" + txtfromdate.Text + "&todate=" + txttodate.Text)

            ElseIf rdbgeneric.Checked Then

                Server.Transfer("GenericAccount.aspx?interfaceid=" + ddlinterface.SelectedValue + "&interfacename=" + ddlinterface.SelectedItem.Text + "&fromdate= " + txtfromdate.Text + "&todate=" + txttodate.Text)

            End If



        End Sub
    End Class
End Namespace
