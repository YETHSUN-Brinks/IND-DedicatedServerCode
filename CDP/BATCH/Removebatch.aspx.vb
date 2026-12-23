Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class reasignatm
        Inherits System.Web.UI.Page


        Protected Sub btnclose_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnclose.ServerClick
            Response.Redirect("BatchGenrateview.aspx")
        End Sub
    End Class

End Namespace
