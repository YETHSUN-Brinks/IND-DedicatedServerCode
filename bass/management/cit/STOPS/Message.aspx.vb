Imports System
Imports BASS
Imports System.Text
Partial Class Message
    Inherits System.Web.UI.Page
    Dim jscript As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Page.IsPostBack = False Then
            If Request.QueryString("flg") = "TOA" Then
                Me.lbltitle.Text = "Taken Over Stops has been Approved successfully."
            ElseIf Request.QueryString("flg") = "TOR" Then
                Me.lbltitle.Text = "Taken Over Stops has been Rejected successfully."
            ElseIf Request.QueryString("flg") = "NHO" Then
                Me.lbltitle.Text = "Stops hand over request has been successfull."
            ElseIf Request.QueryString("flg") = "HOR" Then
                Me.lbltitle.Text = "Hand over stops has been reject successfully."
            ElseIf Request.QueryString("flg") = "HOA" Then
                Me.lbltitle.Text = "Hand over stops has been approved successfully."
            End If
            Call BindRepeater()

            'jscript = "<script language=JavaScript>window.opener.location.reload(false); <" & "/" & "script>"
            jscript = "<script language=JavaScript>window.opener.__doPostBack('ibsearch',''); <" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        End If
    End Sub
    Private Sub BindRepeater()
        Dim ds As New DataSet
        ds = Session("stopds")
        Me.rptr.DataSource = ds.Tables("T_Stop").DefaultView
        Me.rptr.DataBind()
    End Sub
    
End Class
