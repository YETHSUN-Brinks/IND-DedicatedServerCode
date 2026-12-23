Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient
Imports BASS
Imports System.IO

Partial Class BurialAccount_BurialDisplayPhoto
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Call BindBurialPhoto()
        End If
    End Sub

    Private Sub BindBurialPhoto()
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial

        Dim dsBurialPhoto As DataSet = Obj.BindBurialPhoto()

   
        Me.dlBurialPhoto.DataSource = dsBurialPhoto
        Me.dlBurialPhoto.DataBind()

    End Sub

    

End Class
