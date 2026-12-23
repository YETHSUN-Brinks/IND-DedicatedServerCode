
Partial Class errormsg
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Page.IsPostBack = False Then
            Me.lblcr.Text = "(c) Copyright Brinks Arya India Pvt. Ltd."
            If Request.QueryString("flg") = "1" Then
                Me.lblerrormessage.Text = "Your session is expired. Please close the window & try to login again."
            ElseIf Request.QueryString("flg") = "2" Then
                Me.lblerrormessage.Text = "Stop status is changed."
            ElseIf Request.QueryString("flg") = "3" Then
                Me.lblerrormessage.Text = "Access denied <br> - Please contact system administrator."
            ElseIf Request.QueryString("flg") = "TOEDIT" Then
                Me.lblerrormessage.Text = "Stop cannot be edit because stop status is changed to hand over request."
            End If
        End If

    End Sub
End Class
