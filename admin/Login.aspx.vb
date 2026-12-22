Imports System
Imports System.IO
Imports System.Data
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.Security
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Imports Admin.BrinksArya.BusinessLogicLayer.Common
Imports System.DirectoryServices.Protocols
Imports System.DirectoryServices
Imports System.DirectoryServices.AccountManagement
Imports ActiveDs
Imports System.Web.Hosting
Imports GADLoginServiceReference

Namespace admin
    Public Class Login
        Inherits System.Web.UI.Page
        Private UserId As String
        Private UserName As String
        Public GADDAys As Integer
	Dim RetValue As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.ID = "lblogin"

        End Sub

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
	 
	Dim _url As String = Request.ServerVariables("SERVER_NAME")
            'Dim _url As String = "10.195.20.20"

            Dim sqlParams(2) As SqlParameter

            sqlParams(0) = New SqlParameter("@url", _url)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            RetValue = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_GetIPAccessParam", sqlParams)
            'RetValue = sqlParams(1).Value
            If RetValue = 0 Then

                'Server.Transfer("~/Common/ErrorPage.aspx")
                'Response.Redirect("~/ErrorPage.aspx")
            End If
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            ''Put user code to initialize the page here
            'bUserAddAccess = False
            'bUserDeleteAccess = False
            'bUserEditAccess = False
            Dim ObjCommon As New Admin.BrinksArya.BusinessLogicLayer.Common
            Call SetDataBaseServerName()
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "Focus", ObjCommon.setFocus(txtUserid.ID))

        End Sub
        Private Sub SetDataBaseServerName()
            Dim connectionstring As String = ConfigurationManager.AppSettings("ConnectionString")
            Dim constr1 As String = connectionstring.Split(";").GetValue(0)
            Dim constr2 As String = constr1.Split("=").GetValue(1)
            If constr2 = "10.195.20.249" Then
                Me.lblserver.Visible = False
            Else
                Me.lblserver.Visible = True
                Me.lblserver.Text = constr2
            End If

        End Sub
        Private Function ChkGADForValidBranchid() As Integer
            Dim jscript As String = ""
            Dim isGADUser As Integer
            'Dim branchidlst As String
            Dim value As Integer = 0
            'branchidlst = ConfigurationManager.AppSettings("BranchIdsGAD")
            Dim validate As Integer

            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            validate = ValidateUserForValidBranches(txtUserid.Value, txtPassword.Value)

            isGADUser = ValidateGADUser(txtUserid.Value, txtPassword.Value)
            If (isGADUser > 0) Then
                Session("UserName") = txtUserid.Value

                value = GADServicestatus(txtUserid.Value, txtPassword.Value)
                'AuthenticateUser(txtUserid.Value, txtPassword.Value)
                Select Case value
                    Case 1
                      
                        Session("UserName") = txtUserid.Value
                        FormsAuthentication.RedirectFromLoginPage(Session("Username"), False)
                        Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
                    Case 2
                        jscript = "<script language=JavaScript>alert('Invalid Password')</script>"
                    Case 3
                        jscript = "<script language=JavaScript>alert('Contact Admin')</script>"
                    Case 4
                        jscript = "<script language=JavaScript>alert('Your Account is locked.Please Contact to Administrator to unlock the account')</script>"
                    Case 5
                        jscript = "<script language=JavaScript>alert('Other Error - Contact Admin')</script>"
                    Case 6
                        jscript = "<script language=JavaScript>alert('Invalid User Name')</script>"
                    Case 7
                        jscript = "<script language=JavaScript>alert('Your password is expired.Please change your windows account password')</script>"                 
                    Case Else
                        jscript = "<script language=JavaScript>alert('Invalid user name or password')</script>"
                End Select
                '  FormsAuthentication.RedirectFromLoginPage(Session("Username"), False)
                'ElseIf (isGADUser > 0) And (chkBranch = 0) And (Validate() > 0) Then
                '    jscript = "<script language=JavaScript>alert('You are not authorised for GAD Authentication. Please login with system credentials')<" & "/" & "script>"
            ElseIf validate = -1 Then
                'Dim jscript As String
                jscript = "<script language=JavaScript>alert('This Username and Password does not exist. If you are registered with Windows account then please use the same to login.')<" & "/" & "script>"
                '  Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            ElseIf validate = -2 Then
                ' Dim jscript As String
                jscript = "<script language=JavaScript>alert('You are already Logged In ,Please Logout from their or Retry after few minutes Or Contact to Administrator.')</script>"

                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            ElseIf (validate > 0) Then
                Session("UserName") = txtUserid.Value
                Server.Transfer("GADRegistration.aspx")
                'Response.Redirect("GADRegistration.aspx", True)
                'ElseIf (validate > 0) Then
                '    Session("UserName") = txtUserid.Value
                '    FormsAuthentication.RedirectFromLoginPage(Session("Username"), False)
                '    Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
            End If

            

        End Function
        Private Function AuthorizationForOtherBranchid() As Integer
            Dim jscript As String = ""
            Dim isGADUser As Integer
            'Dim branchidlst As String

            'branchidlst = ConfigurationManager.AppSettings("BranchIdsGAD")
            Dim validate As Integer

            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            validate = ValidateUser(txtUserid.Value, txtPassword.Value)

            'If validate = -1 Then
            '    'Dim jscript As String
            '    jscript = "<script language=JavaScript>alert('This Username and Password does not exist. If you are registered with Windows account then please use the same to login.')<" & "/" & "script>"
            '    '  Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            'ElseIf validate = -2 Then
            '    ' Dim jscript As String
            '    jscript = "<script language=JavaScript>alert('You are already Logged In ,Please Logout from their or Retry after few minutes Or Contact to Administrator.')</script>"

            '    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            'ElseIf (validate > 0) Then
            '    Session("UserName") = txtUserid.Value
            '    Server.Transfer("GADRegistration.aspx", True)
            If (validate > 0) Then
                Session("UserName") = txtUserid.Value
                FormsAuthentication.RedirectFromLoginPage(Session("Username"), False)
                Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
            ElseIf validate = -1 Then
                'Dim jscript As String
                jscript = "<script language=JavaScript>alert('Invalid User Name or Password, Please re-enter username and password')</script>"
                '  Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            ElseIf validate = -2 Then
                ' Dim jscript As String
                jscript = "<script language=JavaScript>alert('You are already Logged In ,Please Logout from their or Retry after few minutes Or Contact to Administrator.')</script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)

            ElseIf validate = -3 Then 'Password Expired
                Session("UserName") = txtUserid.Value

                Response.Redirect("changepass.aspx?uname=" & Me.txtUserid.Value & "&uid=" & Session("UserId") & "&flg=" & Session("flg"))
                'End If
            ElseIf validate = -4 Then
                Session("UserName") = txtUserid.Value

                Response.Redirect("changepass.aspx?uname=" & Me.txtUserid.Value & "&uid=" & Session("UserId") & "&flg=" & Session("flg"))
            End If


            'End If
            RegisterClientScriptBlock("scr", jscript)
        End Function
        Private Sub lblogin_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblogin.ServerClick
            Dim ObjCommon As New Common
            Dim chkBranch As Integer
            Dim jscript As String = ""
            Dim branchID As String
            Dim branchidlst As String
            Dim basssatatusgd As Integer
            branchidlst = ConfigurationManager.AppSettings("BranchIdsGAD")


            'Dim validate As Integer
            'Dim obj As SqlDataReader = ObjCommon.getBranchID(txtUserid.Value.Trim)
            Dim obj As SqlDataReader
            Dim ObjLocValidate As New Dal.ClsLogin
            obj = ObjLocValidate.FubPubValidateUser(txtUserid.Value.Trim)

            'obj = ObjCommon.getBranchID(txtUserid.Value.Trim)

            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            'validate = ValidateUser(txtUserid.Value, txtPassword.Value)
            'isGADUser = ValidateGADUser(txtUserid.Value, txtPassword.Value)
            Dim Gaddata As DataSet = GetApplicatioGAd(29)
            If Gaddata.Tables(0).Rows.Count > 0 Then
                GADDAys = Gaddata.Tables(0).Rows(0)("pvalue").ToString()
                basssatatusgd = Gaddata.Tables(0).Rows(1)("pvalue").ToString()
            End If


            If obj.HasRows Then
                Do While obj.Read
                    branchID = obj("branchid")
                    If (branchID.Length = 1) Then
                        branchID = "0" + branchID
                    End If

                Loop
                chkBranch = InStr(branchidlst, branchID)
                If chkBranch <> 0 Then
                    If basssatatusgd = 1 Then

                        ChkGADForValidBranchid()

                    Else

                        AuthorizationForOtherBranchid()

                    End If


                Else
                    AuthorizationForOtherBranchid()
                End If
            Else
                jscript = "<script language=JavaScript>alert('Invalid User Name.')</script>"
            End If


            RegisterClientScriptBlock("scr", jscript)
            'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            ' Catch er As Exception
            '    TrapError(er)
            '   End Try

        End Sub 'lblogin_ServerClick



        '*************************************************
        ' ValidateUser() function validates user
        '*************************************************
        Private Function ValidateUserForValidBranches(ByVal UserName As String, ByVal Password As String) As Integer
            Dim ObjCommon As New Common
            Dim RetFlag As Integer
            Dim Dy, PassDur, RemindDur As Integer
            Dim LastPassChangeDate As Date
            Dim obj As SqlDataReader = ObjCommon.GetConnectionString(UserName, Password)
            Dim ObjConfig As New ConfigSettings
            Dim itmList As ConfigSettingCollection
            If obj.HasRows Then
                Do While obj.Read
                    If Convert.ToInt32(obj("userid")) > 0 Then
                        LastPassChangeDate = obj("lastpasschange")
                        Dy = DateDiff(DateInterval.Day, Convert.ToDateTime(LastPassChangeDate), Date.Now, Microsoft.VisualBasic.FirstDayOfWeek.Monday)
                        ObjConfig.WhereClause = " where code in (10,11)"
                        itmList = ObjConfig.GetConfigSettings(False)
                        PassDur = itmList(0).pvalue
                        RemindDur = itmList(1).pvalue

                        'If PassDur <> 0 Or RemindDur <> 0 Then
                        'If Dy < PassDur Then
                        '    If (PassDur - Dy) <= RemindDur And (PassDur - Dy) >= 1 Then
                        '        Call SessionValue(obj)
                        '        Session("remindday") = PassDur - Dy
                        '        Session("UserName") = Me.txtUserid.Value
                        '        Session("flg") = 1 'Remind a password
                        '        RetFlag = -4 ' Redirect To Password Change Page Remind To Change The Password
                        '    Else
                        Session("UserId") = obj("userid")
                        'Session("UserTypeId") = obj("usertypeid")
                        Session("branchid") = obj("branchid")
                        Session("countryid") = obj("countryid")
                        Session("branchids") = obj("branchids")
                        Session("agencyid") = obj("agencyid")
                        Session("agencyids") = obj("agencyids")
                        Try
                            If Session("agencyid") <> Nothing And Session("agencyid") <> 0 Then
                                If Session("agencyids") <> Nothing And Session("agencyids") <> 0 Then
                                    Session("agencyids") = Session("agencyid") & "," & Session("agencyids")
                                Else
                                    Session("agencyids") = Session("agencyid")
                                End If
                            End If
                        Catch ex As Exception
                            Session("agencyids") = Session("agencyid")
                        End Try
                        Session("agencyname") = obj("agencyname")
                        Session("BRANCH_IDS") = " where branchid in (" & Session("branchids") & ")"
                        Session("CASH_BRANCH") = " where cashbranchid in (" & Session("branchids") & ")"
                        Session("BRANCH_IDS_ATM") = " branchid in (" & Session("branchids") & ")"
                        Session("GroupId") = obj("groupid")
                        Session("isGADEnabled") = obj("isGADEnabled")
                        RetFlag = Convert.ToInt32(obj("userid"))
                        Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
                        'ObjCommon.UpdateAllXml()
                        RetFlag = Convert.ToInt32(obj("userid")) 'Redirect To Main Menu
                        '        'Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
                        '    End If
                        'Else
                        '    Session("UserId") = obj("userid")
                        '    Session("UserStatusID") = ""
                        '    RetFlag = -3 'Password Is Expired And Redirect To Password Change Page
                        '    Session("flg") = 2 'Password change
                        'End If
                    Else
                        'Call SessionValue(obj)
                        RetFlag = Convert.ToInt32(obj("userid")) 'Redirect To Main Menu
                        'End If
                        'Else
                        'RetFlag = Convert.ToInt32(obj("userid")) 'Wrong Password Or User Name
                    End If
                Loop
            End If
            ObjConfig.Dispose()
            ObjConfig = Nothing
            obj.Close()
            obj = Nothing
            ObjCommon.Dispose()
            Return RetFlag
        End Function
        Private Function ValidateUser(ByVal UserName As String, ByVal Password As String) As Integer
            Dim ObjCommon As New Common
            Dim RetFlag As Integer
            Dim Dy, PassDur, RemindDur As Integer
            Dim LastPassChangeDate As Date

            'Dim obj As SqlDataReader = ObjCommon.GetConnectionString(UserName, Password)
            Dim ObjLocValidate As New Dal.ClsLogin
            Dim obj As SqlDataReader = ObjLocValidate.FubPubAuthenticUser(UserName, Password)

            ' Dim obj As SqlDataReader = ObjCommon.GetConnectionString(UserName, Password)
            Dim ObjConfig As New ConfigSettings
            Dim itmList As ConfigSettingCollection
            If obj.HasRows Then
                Do While obj.Read
                    If Convert.ToInt32(obj("userid")) > 0 Then
                        'branchID = obj("branchid")
                        LastPassChangeDate = obj("lastpasschange")
                        Dy = DateDiff(DateInterval.Day, Convert.ToDateTime(LastPassChangeDate), Date.Now, Microsoft.VisualBasic.FirstDayOfWeek.Monday)
                        ObjConfig.WhereClause = " where code in (10,11)"
                        itmList = ObjConfig.GetConfigSettings(False)
                        PassDur = itmList(0).pvalue
                        RemindDur = itmList(1).pvalue
                        Session("fname") = obj("fname")
                        Session("branchname") = obj("branchname")
                        Session("agencyid") = obj("agencyid")
                        Session("agencyids") = obj("agencyids")
                        Try
                            If Session("agencyid") <> Nothing And Session("agencyid") <> 0 Then
                                If Session("agencyids") <> Nothing And Session("agencyids") <> 0 Then
                                    Session("agencyids") = Session("agencyid") & "," & Session("agencyids")
                                Else
                                    Session("agencyids") = Session("agencyid")
                                End If
                            End If
                        Catch ex As Exception
                            Session("agencyids") = Session("agencyid")
                        End Try
                        Session("agencyname") = obj("agencyname")
                        If PassDur <> 0 Or RemindDur <> 0 Then
                            If Dy < PassDur Then
                                If (PassDur - Dy) <= RemindDur And (PassDur - Dy) >= 1 Then
                                    Call SessionValue(obj)
                                    Session("remindday") = PassDur - Dy
                                    Session("UserName") = Me.txtUserid.Value
                                    Session("flg") = 1 'Remind a password
                                    Session("SGDispatcherID") = obj("SGDispatcherID")
                                    Session("CenconDispatcherID") = obj("CenconDispatcherID")
                                    'Session("branchid") = 0
                                    'Session("countryid") = obj("countryid")
                                    'Session("branchids") = obj("branchids")
                                    Session("BRANCH_IDS") = " where branchid in (" & Session("branchids") & ")"
                                    'Session("CASH_BRANCH") = " where cashbranchid in (" & Session("branchids") & ")"
                                    'Session("BRANCH_IDS_ATM") = " branchid in (" & Session("branchids") & ")"
                                    'Session("GroupId") = obj("groupid")
                                    'Session("isGADEnabled") = obj("isGADEnabled")
                                    RetFlag = -4 ' Redirect To Password Change Page Remind To Change The Password
                                Else
                                    Call SessionValue(obj)
                                    Session("UserId") = obj("userid")
                                    'Session("UserTypeId") = obj("usertypeid")
                                    Session("branchid") = obj("branchid")
                                    Session("countryid") = obj("countryid")
                                    Session("branchids") = obj("branchids")
                                    Session("BRANCH_IDS") = " where branchid in (" & Session("branchids") & ")"
                                    Session("CASH_BRANCH") = " where cashbranchid in (" & Session("branchids") & ")"
                                    Session("BRANCH_IDS_ATM") = " branchid in (" & Session("branchids") & ")"
                                    Session("GroupId") = obj("groupid")
                                    Session("isGADEnabled") = obj("isGADEnabled")
                                    RetFlag = Convert.ToInt32(obj("userid"))

                                    'Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
                                    Call SessionValue(obj)
                                    Session("SGDispatcherID") = obj("SGDispatcherID")
                                    Session("CenconDispatcherID") = obj("CenconDispatcherID")
                                    RetFlag = Convert.ToInt32(obj("userid")) 'Redirect To Main Menu
                                    'Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
                                End If
                            Else
                                Session("UserId") = obj("userid")
                                Session("UserStatusID") = ""
                                'Session("branchid") = 0
                                'Session("countryid") = obj("countryid")
                                'Session("branchids") = obj("branchids")
                                'Session("BRANCH_IDS") = " where branchid in (" & Session("branchids") & ")"
                                'Session("CASH_BRANCH") = " where cashbranchid in (" & Session("branchids") & ")"
                                'Session("BRANCH_IDS_ATM") = " branchid in (" & Session("branchids") & ")"
                                'Session("GroupId") = obj("groupid")
                                'Session("isGADEnabled") = obj("isGADEnabled")
                                RetFlag = -3 'Password Is Expired And Redirect To Password Change Page
                                Session("flg") = 2 'Password change
                            End If
                        Else
                            Call SessionValue(obj)
                            RetFlag = Convert.ToInt32(obj("userid")) 'Redirect To Main Menu
                        End If
                    Else
                        RetFlag = Convert.ToInt32(obj("userid")) 'Wrong Password Or User Name
                    End If
                Loop
            End If
            ObjConfig.Dispose()
            ObjConfig = Nothing
            obj.Close()
            obj = Nothing
            ObjCommon.Dispose()
            Return RetFlag
        End Function
        Public Function AuthenticateUser(ByVal uid As String, ByVal pwd As String) As System.Nullable(Of Integer)

            Dim Ret As Integer = 0


            Dim pc As New PrincipalContext(ContextType.Domain, "apac.brinksgbl.com")
            Dim isValidate As Boolean

            Dim principal As UserPrincipal
            principal = UserPrincipal.FindByIdentity(pc, uid)
            isValidate = pc.ValidateCredentials(uid, pwd)
            Dim isPasswordExpireddays As Integer = isPasswordExpired(principal)

            If Not principal Is Nothing Then


                If isValidate = True Then

                    If principal.IsAccountLockedOut() = False Then



                        If isPasswordExpireddays <= GADDAys Then

                            Dim gadchwinval As Integer = ConfigurationManager.AppSettings("gadchangepasswin")
                            If gadchwinval = 0 Then
                                Session("UserName") = txtUserid.Value
                                Session("flg") = 1
                                Dim GADflag As Integer = 1
                                Response.Redirect("~/Common/changepass.aspx?uname=" & Me.txtUserid.Value & "&uid=" & Session("UserId") & "&flg=" & Session("flg") & "&remind=" & isPasswordExpireddays & "&GADflag=" & GADflag)
                            Else

                                If isPasswordExpireddays >= 0 Then
                                    Dim jscript As String = ""
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    jscript = "<script language=JavaScript>alert('You are  password is going to be  expire with in " & isPasswordExpireddays & " days ,if you want to change the password please login to windows account.')</script>"

                                    'RegisterClientScriptBlock("scr", jscript)
                                    Ret = 1
                                Else
                                    Ret = 7
                                End If
                            End If

                        Else

                            Ret = 1 'Login Successfully

                        End If




                    Else
                        Ret = 4 '  Account Lock
                    End If


                Else
                    Ret = 2 'Invalid Password 
                End If




            Else
                Ret = 6 ' Invalid User Name 
            End If


            'If isPasswordExpireddays > 2 And isValidate = True Then

            '    Session("UserName") = txtUserid.Value
            '    Session("flg") = 1
            '    Dim GADflag As Integer = 1
            '    Response.Redirect("~/Common/changepass.aspx?uname=" & Me.txtUserid.Value & "&uid=" & Session("UserId") & "&flg=" & Session("flg") & "&remind=" & isPasswordExpireddays & "&GADflag=" & GADflag)


            'Else

            '    If principal.IsAccountLockedOut() = False Then
            '        If Not principal Is Nothing Then

            '            isValidate = pc.ValidateCredentials(uid, pwd)
            '            If isValidate = True Then
            '                Ret = 1 'Login Successfully
            '            Else
            '                Ret = 2 'Invalid Password
            '            End If
            '        Else
            '            Ret = 6 'Invalid User Name  
            '        End If
            '    Else
            '        Ret = 4 'Account Lock
            '    End If

            'End If
            Return Ret
        End Function
        Public Function isPasswordExpired(ByVal User As UserPrincipal) As System.Nullable(Of Integer)

            Dim status As Boolean

            Using HostingEnvironment.Impersonate()
                Dim entry As System.DirectoryServices.DirectoryEntry = DirectCast(User.GetUnderlyingObject(), System.DirectoryServices.DirectoryEntry)
                Dim native As ActiveDs.IADsUser = DirectCast(entry.NativeObject, ActiveDs.IADsUser)
                Dim passwordExpirationDate As DateTime = native.PasswordExpirationDate
                Dim lastpasswordChange As DateTime = native.PasswordLastChanged

                If Not User.PasswordNeverExpires Then

                    Dim noofdaysToBeExpired As Integer = DateDiff(DateInterval.Day, DateTime.Now(), passwordExpirationDate)
                    Return noofdaysToBeExpired
                    'If DateTime.Compare(passwordExpirationDate, DateTime.Now) <= 2 Then

                    '    Return status = True
                    'End If

                End If
            End Using
        End Function
        Public Function AuthenticateUserNew(ByVal uid As String, ByVal pwd As String) As System.Nullable(Of Integer)
            Dim Ret As Integer = 0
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
                'Dim jscript As String
                'jscript = "<script language=JavaScript>alert('Invalid user name or password'</script>"
                'RegisterClientScriptBlock("scr", jscript)
                Return 0

            End Try
        End Function
        Private Function ValidateGADUser(ByVal UserName As String, ByVal Password As String) As Integer
            Dim ObjCommon As New Common
            Dim RetFlag As Integer
            Dim Dy, PassDur, RemindDur As Integer
            Dim LastPassChangeDate As Date
            Dim obj As SqlDataReader = ObjCommon.checkGADAccess(UserName)
            Dim ObjConfig As New BrinksArya.BusinessLogicLayer.ConfigSettings
            Dim itmList As BrinksArya.BusinessLogicLayer.Collections.ConfigSettingCollection
            If obj.HasRows Then
                Do While obj.Read
                    If Convert.ToInt32(obj("userid")) > 0 Then
                        LastPassChangeDate = obj("lastpasschange")
                        Dy = DateDiff(DateInterval.Day, Convert.ToDateTime(LastPassChangeDate), Date.Now, Microsoft.VisualBasic.FirstDayOfWeek.Monday)
                        ObjConfig.WhereClause = " where code in (10,11)"
                        itmList = ObjConfig.GetConfigSettings(False)
                        PassDur = itmList(0).pvalue
                        RemindDur = itmList(1).pvalue

                        'If PassDur <> 0 Or RemindDur <> 0 Then
                        'If Dy < PassDur Then
                        '    If (PassDur - Dy) <= RemindDur And (PassDur - Dy) >= 1 Then
                        '        Call SessionValue(obj)
                        '        Session("remindday") = PassDur - Dy
                        '        Session("UserName") = Me.txtUserid.Value
                        '        Session("flg") = 1 'Remind a password
                        '        RetFlag = -4 ' Redirect To Password Change Page Remind To Change The Password
                        '    Else
                        Session("UserId") = obj("userid")
                        'Session("UserTypeId") = obj("usertypeid")
                        Session("branchid") = obj("branchid")
                        Session("countryid") = obj("countryid")
                        Session("branchids") = obj("branchids")
                        Session("BRANCH_IDS") = " where branchid in (" & Session("branchids") & ")"
                        Session("CASH_BRANCH") = " where cashbranchid in (" & Session("branchids") & ")"
                        Session("BRANCH_IDS_ATM") = " branchid in (" & Session("branchids") & ")"
                        Session("GroupId") = obj("groupid")
                        Session("agencyid") = obj("agencyid")
                        Session("agencyids") = obj("agencyids")
                        Try
                            If Session("agencyid") <> Nothing And Session("agencyid") <> 0 Then
                                If Session("agencyids") <> Nothing And Session("agencyids") <> 0 Then
                                    Session("agencyids") = Session("agencyid") & "," & Session("agencyids")
                                Else
                                    Session("agencyids") = Session("agencyid")
                                End If
                            End If
                        Catch ex As Exception
                            Session("agencyids") = Session("agencyid")
                        End Try
                        Session("agencyname") = obj("agencyname")
                        Session("isGADEnabled") = obj("isGADEnabled")
                        RetFlag = Convert.ToInt32(obj("userid"))
                        Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
                        Call SessionValue(obj)
                        RetFlag = Convert.ToInt32(obj("userid")) 'Redirect To Main Menu
                        '        'Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
                        '    End If
                        'Else
                        '    Session("UserId") = obj("userid")
                        '    Session("UserStatusID") = ""
                        '    RetFlag = -3 'Password Is Expired And Redirect To Password Change Page
                        '    Session("flg") = 2 'Password change
                        'End If
                    Else
                        'Call SessionValue(obj)
                        RetFlag = Convert.ToInt32(obj("userid")) 'Redirect To Main Menu
                        'End If
                        'Else
                        'RetFlag = Convert.ToInt32(obj("userid")) 'Wrong Password Or User Name
                    End If
                Loop
            End If
            ObjConfig.Dispose()
            ObjConfig = Nothing
            obj.Close()
            obj = Nothing
            ObjCommon.Dispose()
            Return RetFlag
        End Function
        Private Sub SessionValue(ByVal obj As SqlDataReader)
            Session("UserId") = obj("userid")
            'Session("UserTypeId") = obj("usertypeid")
            Session("branchid") = obj("branchid")
            Session("countryid") = obj("countryid")
            Session("branchids") = obj("branchids")
            Session("agencyid") = obj("agencyid")
            Session("agencyids") = obj("agencyids")
            Try
                If Session("agencyid") <> Nothing And Session("agencyid") <> 0 Then
                    If Session("agencyids") <> Nothing And Session("agencyids") <> 0 Then
                        Session("agencyids") = Session("agencyid") & "," & Session("agencyids")
                    Else
                        Session("agencyids") = Session("agencyid")
                    End If
                End If
            Catch ex As Exception
                Session("agencyids") = Session("agencyid")
            End Try
            Session("agencyname") = obj("agencyname")
            BRANCH_IDS = " where branchid in (" & Session("branchids") & ")"
            CASH_BRANCH = " where cashbranchid in (" & Session("branchids") & ")"
            BRANCH_IDS_ATM = "branchid in (" & Session("branchids") & ")"
            Session("GroupId") = obj("groupid")
            Session("UserStatusID") = Insert(Session("UserId"), Session.SessionID, Request.UserHostAddress)
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Public Function Insert(ByVal userid As String, ByVal sessionid As String, ByVal clientip As String) As Integer
            Dim sqlParams(4) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@userid", userid)
            sqlParams(1) = New SqlParameter("@sessionid", sessionid)
            sqlParams(2) = New SqlParameter("@userip", clientip)
            sqlParams(3) = New SqlParameter("@interfacename", "eAdmin")
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_InsertUserStatus", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save

        Public Function GetApplicatioGAd(ByVal Applicationid As Integer) As DataSet

            Dim SqlQuery As String = "Select * from T_Parameters where code in(29,11)"

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

        End Function

        Public Function GADServicestatus(ByVal uid As String, ByVal pwd As String) As System.Nullable(Of Integer)
            Dim Ret As Integer = 0
            Dim RetValue As Integer
            Dim gadchwinval As Integer = ConfigurationManager.AppSettings("gadchangepasswin")
            Dim PasswordExpireddays As Integer
            Dim GADClient As New GADLoginServiceClient
            RetValue = GADClient.AuthenticateUser(uid, pwd, GADDAys, gadchwinval)
            PasswordExpireddays = GADClient.isPasswordExpireddays(uid, pwd)
            Session("PasswordExpireddays") = PasswordExpireddays
            If RetValue = 8 Then
                Session("UserName") = txtUserid.Value
                Session("flg") = 1
                Dim GADflag As Integer = 1
                Response.Redirect("~/Common/changepass.aspx?uname=" & Me.txtUserid.Value & "&uid=" & Session("UserId") & "&flg=" & Session("flg") & "&remind=" & PasswordExpireddays & "&GADflag=" & GADflag)
            ElseIf RetValue = 9 Then
                Session("GAD") = 1
                Ret = 1 ' Gad Login Successfully with message show expire days
            ElseIf RetValue = 7 Then
                Ret = 7
            ElseIf RetValue = 6 Then
                Ret = 6 ' Invalid User Name 
            ElseIf RetValue = 4 Then
                Ret = 4 '  Account Lock
            ElseIf RetValue = 2 Then
                Ret = 2 'Invalid Password 
            ElseIf RetValue = 1 Then
                Ret = 1 'Login Successfully
            End If

            Return Ret
        End Function

       
    End Class

End Namespace
