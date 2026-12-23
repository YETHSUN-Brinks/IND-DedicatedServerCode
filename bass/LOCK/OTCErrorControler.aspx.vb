Imports System.Xml
Imports System.Data.SqlClient
Imports System.Data

Namespace OTC
    Partial Class OTCErrorControler
        Inherits System.Web.UI.Page

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                Dim c_attempt As Integer
                c_attempt = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionstring"), CommandType.Text, "select pvalue from t_parameters where paramid=" & ConfigurationManager.AppSettings("c_attempt"))
                Me.Silverlight2.InitParameters = "userid =" & Session("UserId") & ",GroupId=" & Session("GroupId") & ",branchids=" & Session("branchids") & ",c_attempt=" & c_attempt
            End If
        End Sub

        Protected Sub BtnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnHome.Click
            Response.Redirect("~/default.aspx")
        End Sub

    End Class
End Namespace