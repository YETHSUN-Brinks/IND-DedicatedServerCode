<%@ Application Language="VB" %>

<script runat="server">

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application startup
    End Sub
    
    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application shutdown
        ' Fires when the application ends
        Dim str As String
        str = Session("UserStatusID")
        If Not Session("UserStatusID") Is Nothing Then
            Update(Session("UserStatusID"))
        End If
        Session.Clear()
        Session.Abandon()
        Session.RemoveAll()
    End Sub
        
    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when an unhandled error occurs
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a new session is started
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a session ends. 
        ' Note: The Session_End event is raised only when the sessionstate mode
        ' is set to InProc in the Web.config file. If session mode is set to StateServer 
        ' or SQLServer, the event is not raised.
        ' Fires when the session ends
        Dim str As String = Session("UserStatusID")
        If Not Session("UserStatusID") Is Nothing Then
            Update(Session("UserStatusID"))
        End If
        Session.Clear()
        Session.Abandon()
        Session.RemoveAll()

        Server.Transfer("~/logout.aspx")
    End Sub
       
    Protected Sub Application_BeginRequest(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim url As String = Request.ApplicationPath
        If url.Trim.Equals("/") Then
            Application("APPLICATION_PATH") = ""
        Else
            Application("APPLICATION_PATH") = url
        End If
    End Sub
       
    Public Function Update(ByVal sessionid As String) As Integer
        Dim sqlParams(2) As SqlParameter
        Dim RetValue As Integer
        sqlParams(0) = New SqlParameter("@sessionid", sessionid)
        sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
        BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateUserStatus", sqlParams)
        RetValue = sqlParams(1).Value
        sqlParams = Nothing
        Return RetValue
    End Function 'Save
</script>