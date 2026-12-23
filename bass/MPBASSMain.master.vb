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
                                   "<font size=5 color=#ffffff face=Impact>Routing</font>&nbsp;" & _
                                   "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                                   "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" 
                                  ' "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("servername1") & " </font>"

                lblusername.Text = " " & Session("UserName")
                imglogo.ImageUrl = "Images/logo.gif"
                lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd."
                athelp.HRef = "#"
                athelp.HRef = "#"
                atso.HRef = "Logout.aspx"
                If Request.Url.AbsolutePath.ToString = "/BASS/management/atm/atm/editatmlock.aspx" Then
                    mybody.Attributes.Add("onLoad", "testlock();")
                End If
                'If ConfigurationManager.AppSettings("servername") = "Live" Then
                '    Me.approveatm1.Visible = False
                'Else
                '    Me.approveatm1.Visible = True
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
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertUserDetail", sqlParams)
        RetValue = sqlParams(2).Value
        sqlParams = Nothing
        Return RetValue
    End Function 'Save
    Public Function GetPermission(ByVal pagename As String) As Long
        ' Dim st As String = Request.FilePath
        ' Dim al As Array = st.Split("/")
        ' Dim al As Array = st.Split("/")
        Dim sqlParams(3) As SqlParameter
        Dim RetValue As Long
        sqlParams(0) = New SqlParameter(("@PageName"), pagename)
        sqlParams(1) = New SqlParameter(("@groupid"), Session("GroupId"))
        sqlParams(2) = New SqlParameter(("@accessid"), Convert.ToInt64(0))
        sqlParams(2).Direction = ParameterDirection.Output
        sqlParams(3) = New SqlParameter("@RetValue", SqlDbType.BigInt, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_Authorize", sqlParams)
        RetValue = sqlParams(2).Value
        Session("IsAddAllowed") = (RetValue And 2) / 2
        Session("IsEditAllowed") = (RetValue And 4) / 4
        Session("IsDeleteAllowed") = (RetValue And 8) / 8
        Session("IsApproveAllowed") = (RetValue And 16) / 16
        Session("IsRejectAllowed") = (RetValue And 32) / 32
        Session("IsCopyAllowed") = (RetValue And 64) / 64
        Session("IsAddAtmAllowed") = (RetValue And 128) / 128
        Session("IsAddStopAllowed") = (RetValue And 256) / 256
        Session("IsCompleteAllowed") = (RetValue And 512) / 512
        Session("IsCloseRouteAllowed") = (RetValue And 1024) / 1024
        Session("IsBreakDown") = (RetValue And 4096) / 4096
        Session("IsCancelAtm") = (RetValue And 8192) / 8192
        Session("IsAssignAtmOffAllowed") = (RetValue And 32768) / 32768
        Session("IsAtmLockInformationAllowed") = (RetValue And 65536) / 65536
        Session("IsAtmAccessoriesAllowed") = (RetValue And 131072) / 131072
        Session("IsTransferTakeoverAllowed") = (RetValue And 262144) / 262144
        Session("IsAddAdhocATMAllowed") = (RetValue And 524288) / 524288
        Session("IsFinalizeAllow") = (RetValue And 1048576) / 1048576
        Session("IsAtmTransfer") = (RetValue And 2097152) / 2097152
        Session("IsReOpen") = (RetValue And 4194304) / 4194304
        ''' New Changes Start
        Session("IsCheckIn") = (RetValue And 536870912) / 536870912
        Session("IsCheckOut") = (RetValue And 1073741824) / 1073741824
        Session("isMHLockAccessForClose") = (RetValue And 2147483648) / 2147483648
        Session("isSNGLockAccessForClose") = (RetValue And 4294967296) / 4294967296
        Session("isSiteRestrication") = (RetValue And 8589934592) / 8589934592
        Session("IsOnRoll") = (RetValue And 17179869184) / 17179869184
        Session("IsOffRoll") = (RetValue And 34359738368) / 34359738368
        Session("ISAssignApacAccount") = (RetValue And 68719476736) / 68719476736
		 Session("ROUTEIMEI") = (RetValue And 274877906944) / 274877906944


        ''' New Changes End
        sqlParams = Nothing
        Return RetValue
    End Function
End Class
