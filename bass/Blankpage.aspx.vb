Namespace BASS

    Public Class Blankpage
        Inherits System.Web.UI.Page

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
            Master.Page.Title = "Blank Page"
            If Request.QueryString("id") = "RS" Then
                Me.lbltitle.Text = "Route Sheet cannot be reassign"
                Me.lblmsg.ForeColor = Color.Red
                Me.lblmsg.Font.Size = 10
                Me.lblmsg.Text = "You cannot reassign atm because one or more atm have already been attended by atm officer.<br/> Please use ecall to reassign atm."
                Me.bnback.Visible = True
            ElseIf Request.QueryString("id") = "RA" Then
                Me.lbltitle.Text = "Route Already Reassigned "
                Me.lblmsg.ForeColor = Color.Red
                Me.lblmsg.Font.Size = 10
                Me.lblmsg.Text = "You cannot reassign atm officer because previous reassign atm officer request is still not approved by CSC.<br/> Please contact CSC to approve pending reassign atm officer request and then retry."
                Me.bnback.Visible = True
            ElseIf Request.QueryString("id") = "AtmC" Then
                Me.lbltitle.Text = "Atm Already Cancelled"
                Me.lblmsg.ForeColor = Color.Red
                Me.lblmsg.Font.Size = 10
                Me.lblmsg.Text = "You cannot cancel atm because atm have already been cancelled by " & Request.QueryString("Name")
                Me.bnback.Visible = True
            End If
        End Sub

        'Protected Sub bnback_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bnback.Click
        '    Dim path As String = Server.MapPath("/Run/Rs/rslist.aspx")
        '    Response.Redirect("/Bass/Run/Rs/rslist.aspx")
        'End Sub
    End Class

End Namespace
