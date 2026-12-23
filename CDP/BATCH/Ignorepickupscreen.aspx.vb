Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class Ignorepickupscreen
        Inherits System.Web.UI.Page


        Protected Sub btnsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Response.Redirect("Ignorelisting.aspx")
        End Sub
    End Class

End Namespace
