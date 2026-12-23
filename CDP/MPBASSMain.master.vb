Imports System.Data
Imports System.Data.SqlClient
Partial Class MPBASSMain
    Inherits System.Web.UI.MasterPage
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Session("UserId") = Nothing Then
            Server.Transfer("~\logout.aspx")
        Else
            If Not Page.IsPostBack Then
                lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks </font>" & _
                                  "<font size=5 color=#ffffff face=impact><i>e</i></font>&nbsp;" & _
                                  "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" & _
                                  "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                                  "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" & _
                                  "<font size=5 color=#ffffff face=Impact>" &  " </font>"
                lblusername.Text = " " & Session("UserName")
                imglogo.ImageUrl = "Images/logo.gif"
                lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd."
                athelp.HRef = "#"
                athelp.HRef = "#"
                atso.HRef = "Logout.aspx"
                If Request.Url.AbsolutePath.ToString = "/BASS/management/atm/atm/editatmlock.aspx" Then
                    mybody.Attributes.Add("onLoad", "testlock();")
                End If
                'mybody.Attributes.Add("onLoad", "window.setTimeout(""window.location.href='login.aspx'""," & (Session.Timeout * 60 * 1000) + 10000 & ");")
                'Dim mypage As String = Application("APPLICATION_PATH") & "/Logout.aspx"
                '   mybody.Attributes.Add("onLoad", "window.setTimeout(""window.location.href='" & mypage & "'"",10000);")
                If Not Session("UserStatusID").ToString = "" Then
                    InsertPage(Session("UserStatusID"), Request.Url.ToString)
                End If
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
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertUserDetail", sqlParams)
        RetValue = sqlParams(2).Value
        sqlParams = Nothing
        Return RetValue
    End Function 'Save
    Public Function GetPermission(ByVal pagename As String) As Integer
        ' Dim st As String = Request.FilePath
        ' Dim al As Array = st.Split("/")
        Dim sqlParams(3) As SqlParameter
        Dim RetValue As Integer
        sqlParams(0) = New SqlParameter(("@PageName"), pagename)
        sqlParams(1) = New SqlParameter(("@groupid"), Session("GroupId"))
        sqlParams(2) = New SqlParameter(("@accessid"), Convert.ToInt64(0))
        sqlParams(2).Direction = ParameterDirection.Output
        sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Authorize", sqlParams)
        RetValue = sqlParams(2).Value
        Session("IsAddAllowed") = (RetValue And 2) / 2
        Session("IsEditAllowed") = (RetValue And 4) / 4
        Session("IsDeleteAllowed") = (RetValue And 8) / 8
        Session("ISViewInfo") = (RetValue And 16) / 16
        Session("ISViewPending") = (RetValue And 32) / 32
        Session("ISViewCompleted") = (RetValue And 64) / 64
        Session("isConvertAttendedAllowed") = (RetValue And 128) / 128
        Session("isConvertNotAttendedAllowed") = (RetValue And 256) / 256
        Session("isAddNotAttendedAllowed") = (RetValue And 512) / 512
        Session("IsUpload") = (RetValue And 2048) / 2048
        sqlParams = Nothing
        Return RetValue
    End Function
End Class
