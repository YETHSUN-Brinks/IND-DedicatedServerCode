Imports System.Data.SqlClient
'Imports FLMOnline
Imports System.DirectoryServices.Protocols
Imports System.DirectoryServices
Imports BASScsc


Namespace BASScsc
    Partial Class GADRegistration
        Inherits System.Web.UI.Page
        Private UserNameOld As String
        Private UserName As String
        Private domainName As String
        Private password As String
        Public Function AuthenticateUser(ByVal uid As String, ByVal pwd As String) As System.Nullable(Of Integer)
            Dim Ret As Integer = 0
            Dim jscript As String
            Dim APACdomainName As String
            Try
                APACdomainName = ConfigurationManager.AppSettings("APACdomainName")
                Dim de As New DirectoryEntry()
                'de.Path = "LDAP://" + "APAC.brinksgbl.com"
                de.Path = "LDAP://" + APACdomainName
                Dim objADSearcher As New DirectorySearcher(de)
                de.AuthenticationType = AuthenticationTypes.Secure

                objADSearcher.SearchRoot = de
                objADSearcher.Filter = "(SAMAccountName=" + uid + ")"
                Dim results As SearchResult = objADSearcher.FindOne()
                If results IsNot Nothing Then
                    Dim flags As Integer = Integer.Parse(results.Properties("userAccountControl")(0).ToString())

                    If flags = 512 Then
                        Dim de1 As New DirectoryEntry("LDAP://" + APACdomainName, uid, pwd)
                        Dim dsearch As New DirectorySearcher(de1)
                        Dim results1 As SearchResult = Nothing
                        Try
                            results1 = dsearch.FindOne()
                            If results1 IsNot Nothing Then
                                '"Logged In Successfully"
                                Ret = 1
                            Else
                                ' "Invalid Password";
                                Ret = 2
                            End If
                        Catch ex As LdapException
                            If ex.ErrorCode = 49 Then
                                ' "Invalid Password";
                                Ret = 2
                            Else
                                ' "Contact Admin";
                                Ret = 3
                            End If
                        End Try
                    ElseIf flags = 514 Then
                        ' "Account Disabled";
                        Ret = 4
                    Else
                        ' "Other Error - Contact Admin";
                        Ret = 5
                    End If
                Else
                    ' "Invalid User Name";
                    Ret = 6
                End If
                Return Ret
            Catch ex As Exception
                'jscript = "<script language=JavaScript>alert('Invalid user name or password'</script>"
                'RegisterClientScriptBlock("scr", jscript)
                Return 0

            End Try
        End Function

        Protected Sub lblRegister_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblRegister.ServerClick
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            '  Try
            Dim value As Integer
            Dim jscript As String = ""
            Dim UserID As Integer
            Dim retval As Integer
            UserName = txtUserid.Value
            password = txtPassword.Value
            value = AuthenticateUser(UserName, password)
            Select Case value
                Case 1
                    'UserID = Session("UserId")
                    UserNameOld = Session("UserName")
                    UserID = Session("UserId")
                    retval = UpdateGADUser(UserName, UserID, password, UserNameOld)
                    If retval = 1 Then

                        Session("UserName") = txtUserid.Value
                        FormsAuthentication.RedirectFromLoginPage(Session("Username"), False)
                        Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
                    ElseIf retval = -3 Then
                        jscript = "<script language=JavaScript>alert('This APAC userid is already registered. Please use your APAC user id. \n If you dont have APAC userid then please send your request to IT with approval from Manager.')</script>"
                    Else
                        jscript = "<script language=JavaScript>alert('Registartion not successful. Please enter your credentials again')</script>"
                    End If
                Case 2
                    jscript = "<script language=JavaScript>alert('Invalid Password')</script>"
                Case 3
                    jscript = "<script language=JavaScript>alert('Contact Admin')</script>"
                Case 4
                    jscript = "<script language=JavaScript>alert('Account Disabled')</script>"
                Case 5
                    jscript = "<script language=JavaScript>alert('Other Error - Contact Admin')</script>"
                Case 6
                    jscript = "<script language=JavaScript>alert('Invalid User Name')</script>"
                Case Else
                    jscript = "<script language=JavaScript>alert('Invalid user name or password')</script>"
            End Select
            RegisterClientScriptBlock("scr", jscript)
            ' Catch er As Exception
            '    TrapError(er)
            '   End Try


        End Sub
        Public Function UpdateGADUser(ByVal UserName As String, ByVal UserID As Integer, ByVal password As String, ByVal userNameOld As String) As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@username", UserName)
            sqlParams(1) = New SqlParameter("@userID", UserID)
            sqlParams(2) = New SqlParameter("@password", password)
            sqlParams(3) = New SqlParameter("@usernameOld", userNameOld)
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_UpdateGADUser", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Public Function Insert(ByVal userid As String, ByVal sessionid As String, ByVal clientip As String) As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@userid", userid)
            sqlParams(1) = New SqlParameter("@sessionid", sessionid)
            sqlParams(2) = New SqlParameter("@userip", clientip)
            sqlParams(3) = New SqlParameter("@interfacename", "eVehicle")
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertUserStatus", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            RegisterClientScriptBlock("Focus", ObjCommon.setFocus(txtUserid.ID))
            ObjCommon.Dispose()
        End Sub
    End Class

End Namespace
