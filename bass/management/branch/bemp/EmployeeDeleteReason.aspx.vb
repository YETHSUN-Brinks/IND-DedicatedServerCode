Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS
Imports BASS.BrinksArya.BusinessLogicLayer
Partial Class management_branch_bemp_EmployeeDeleteReason
    Inherits System.Web.UI.Page
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Dim scriptString As String = "<script language='JavaScript'> " & "window.opener.document.forms(0).submit(); </script>"

        'If Not Page.ClientScript.IsClientScriptBlockRegistered(scriptString) Then
        '    Page.ClientScript.RegisterClientScriptBlock(Me.[GetType](), "script", scriptString)
        'End If
    End Sub
    Protected Sub btnDelete_Click(sender As Object, e As System.EventArgs) Handles btnDelete.Click
        Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
        If txtReason.Text <> [String].Empty Then
            Dim empid As Integer = Convert.ToInt32(Request.QueryString("ID"))
            Objbranchemployees.employeeid = empid
            Objbranchemployees.Reason = txtReason.Text
            Objbranchemployees.AddedBy = Session("UserId")
            Dim i As Integer = Objbranchemployees.Delete
            If (i > 0) Then
                'Dim scriptString As String = "<script language='JavaScript'> " & "window.opener.document.forms(0).submit(); </script>"

                'If Not Page.ClientScript.IsClientScriptBlockRegistered(scriptString) Then
                '    Page.ClientScript.RegisterClientScriptBlock(Me.[GetType](), "script", scriptString)
                'End If
                ScriptManager.RegisterStartupScript(Me, Me.[GetType](), "alertMessage", "alert('Data Deleted Successfully');", True)
                'lblMsg.Text = "Data is deleted"
                Page.ClientScript.RegisterStartupScript(Me.[GetType](), "CallMyFunction", "RefreshParent()", True)
            End If
        Else
            ScriptManager.RegisterStartupScript(Me, Me.[GetType](), "alertMessage", "alert('Please insert Reason');", True)
        End If
    End Sub
End Class
