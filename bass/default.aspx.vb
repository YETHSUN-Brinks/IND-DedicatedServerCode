Namespace BASS

    Public Class _default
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
            Dim passworddays As Integer = Session("PasswordExpireddays")
            Dim gad As Integer = Session("GAD")
            If gad = 1 Then
                Session("GAD") = 0
                Dim jscript As String = ""
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                jscript = "<script language=JavaScript>alert('You are  password is going to be  expire with in " & passworddays & " days ,if you want to change the password please login to windows account.')</script>"
                RegisterClientScriptBlock("scr", jscript)

            End If

        End Sub

    End Class

End Namespace
