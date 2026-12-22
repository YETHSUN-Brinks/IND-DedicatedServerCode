Imports System.Data
Imports System.Data.SqlClient
Partial Class MPAdminMain
    Inherits System.Web.UI.MasterPage
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Session("UserId") = Nothing Then
            Response.Redirect("~\logout.aspx")
        Else
            If Not Page.IsPostBack Then
                lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;ADMIN  </font><font size=5 color=#ffffff face=Impact>-&nbsp; CSC Server</font>"
                lblusername.Text = " " & Session("UserName")
                imglogo.ImageUrl = "Images/logo.gif"
                lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd."
                athelp.HRef = "#"
                athelp.HRef = "#"
                atso.HRef = "Logout.aspx"
                If Request.Url.AbsolutePath.ToString = "/Admin/management/atm/atm/editatmlock.aspx" Then
                    mybody.Attributes.Add("onLoad", "testlock();")
                End If
		ViewState("Servername") = Request.ServerVariables("SERVER_NAME")
                'mybody.Attributes.Add("onLoad", "window.setTimeout(""window.location.href='login.aspx'""," & (Session.Timeout * 60 * 1000) + 10000 & ");")
                'Dim mypage As String = Application("APPLICATION_PATH") & "/Logout.aspx"
                '   mybody.Attributes.Add("onLoad", "window.setTimeout(""window.location.href='" & mypage & "'"",10000);")
                'If Not Session("UserStatusID").ToString = "" Then
                '    InsertPage(Session("UserStatusID"), Request.Url.ToString)
                'End If
		 Session("Servername") = Request.ServerVariables("SERVER_NAME")
            End If
        End If
    End Sub
    Public Function InsertPage(ByVal userstatusid As String, ByVal urladd As String) As Integer
        Dim sqlParams(3) As SqlParameter
        Dim RetValue As Integer
        sqlParams(0) = New SqlParameter("@userstatusid", userstatusid)
        sqlParams(1) = New SqlParameter("@urladd", urladd)
        sqlParams(2) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertUserDetail", sqlParams)
        RetValue = sqlParams(2).Value
        sqlParams = Nothing
        Return RetValue
    End Function 'Save
End Class
