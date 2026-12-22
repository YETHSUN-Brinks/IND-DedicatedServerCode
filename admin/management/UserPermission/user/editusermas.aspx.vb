Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Imports System.DirectoryServices
Imports System.DirectoryServices.Protocols
Imports System.Xml
Imports Infragistics.Web.UI.ListControls.DropDownItem
Imports System.DirectoryServices.AccountManagement
Imports ActiveDs
Imports GADLoginServiceReference

Namespace admin
    Public Class UserInfo
        Private _empname As String
        Public Property empname() As String
            Get
                Return _empname
            End Get
            Set(ByVal value As String)
                _empname = value
            End Set
        End Property
        Private _username As String
        Public Property username() As String
            Get
                Return _username
            End Get
            Set(ByVal value As String)
                _username = value
            End Set
        End Property
        Private _email As String
        Public Property email() As String
            Get
                Return _email
            End Get
            Set(ByVal value As String)
                _email = value
            End Set
        End Property
        'Dim empname As String
        'Dim username As String
        'Dim email As String
    End Class
    Public Class editusermas
        Inherits System.Web.UI.Page
        'Inherits Infragistics.Web.SampleBrowser.Core.Framework.Web.UI.ASPNET.SamplePage
        'Protected Sub WebDataGrid1_Init(sender As Object, e As EventArgs)
        '    Me.DefaultDataSource.DataFile = Me.GetMdbLocation("Nwind.mdb")
        '    Me.TreeDataSource.DataFile = Me.GetXmlLocation("SampleData.xml")
        'End Sub
        Protected WithEvents ddluser As System.Web.UI.WebControls.DropDownList
        Protected WithEvents imgnew As System.Web.UI.HtmlControls.HtmlImage
        Protected WithEvents imgnew1 As System.Web.UI.HtmlControls.HtmlImage
        Private ViewFlag As Boolean = True
        Private UpdateFlag As Boolean = True

        Public Shared arruserinfo() As GADLoginServiceReference.UserInfo
        Public Shared selectedtext As String

        Public ReadOnly Select_Validation As String = "<b><i><font color=red size=2>Please Select atleast 1 User Acesess</font></i></b>"
        Dim lstuser As New List(Of UserInfo)
        'Public ReadOnly AppREC_ADDED As String = "<b><i>Application User Record saved successfully</i></b>"
        'Public ReadOnly AppREC_MODIDIED As String = "<b><i>Application User Record modified successfully</i></b>"
        'Public ReadOnly AppREC_EXISTS As String = "<b><i><font color=red size=2>Application User Record Already Exists</font></i></b>"
        'Public ReadOnly MobREC_ADDED As String = "<b><i>Mobile User Record saved successfully</i></b>"
        'Public ReadOnly MobREC_MODIDIED As String = "<b><i>Mobile User Record modified successfully</i></b>"
        'Public ReadOnly MobREC_EXISTS As String = "<b><i><font color=red size=2>Mobile User Record Already Exists</font></i></b>"

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim RetVal As Integer
            Try
                Master.Page.Title = " Edit User information"

                If Not IsPostBack Then
                    Dim search As New DirectorySearcher
                    Dim results As SearchResult
                    search.Filter = "(&(objectClass=user)(sn=sm*))"
                    'For Each results In search.FindAll().Contains(txtuser.Text As SearchResult)
                    'Next
                    'results = objADSearcher.fi
                    'GetUserList(txtuser.Text)
                    'dduserinfo.DataSource = lstuser
                    'dduserinfo.DataBind()
                    dduserinfo.CurrentValue = ""

                    regularexppass.Enabled = False
                    rfvpwd.Enabled = False
                    txtpwd.Enabled = False
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        lbltitle.Text = "You are adding the user details"
                        ObjAuthorize.PageName = "userinfo.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        Me.LblPsw.Visible = False
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = False
                        Else
                            If (RetVal And 2) / 2 Then
                                lblpwd.Text = "Password" & STAR
                                Call BindAgency()
                                Call bindbranch()
                                Call BindGroup()
                                Call BindEmployee(-1)
                            Else
                                ViewFlag = False
                            End If
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        lbltitle.Text = "You are editing the user details"
                        ObjAuthorize.PageName = "userinfo.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        '''''
                        regularexppass.Enabled = False
                        rfvpwd.Enabled = False
                        txtpwd.Enabled = False
                        Me.txtpwd.Visible = False
                        Me.LblPsw.Visible = True
                        '''''

                        If RetVal <= 0 Then
                            ViewFlag = False
                        Else
                            If (RetVal And 4) / 4 Then

                                ' lblpwd.Visible = False
                                'txtpwd.Visible = False
                                Call BindAgency()
                                Call bindbranch()
                                Call BindGroup()
                                Call getValues()

                            Else
                                ViewFlag = False
                            End If
                        End If
                    End If
                    Me.lbsubmit.Attributes.Add("Onclick", "return Validate();")

                    RegisterCloseScript()
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag = False Then
                    Server.Transfer("../../../Blankpage.aspx")
                End If
            End Try
        End Sub
        Private Sub GetUserList(userid As String)
            Dim GADClient As New GADLoginServiceClient

            arruserinfo = GADClient.GetUserList(userid)
            dduserinfo.DataSource = arruserinfo
            dduserinfo.DataBind()
          
        End Sub

        Private Sub BindAgency()
            Dim ObjAgency As New BrinksArya.BusinessLogicLayer.Agency
            ObjAgency.WhereClause = "WHERE isdeleted = 0 "
            ObjAgency.OrderBy = " order by agencyname"
            ddlAgency.DataSource = ObjAgency.GetAgency(True)
            ddlAgency.DataBind()
            ObjAgency.Dispose()
        End Sub
        Private Sub BindUser()
            Dim objuser As New User
            objuser.OrderBy = " Order by groupname"
            ddluser.DataSource = objuser.GetUserType(True)
            ddluser.DataBind()
            objuser.Dispose()

        End Sub

        Private Sub BindGroup()
            Dim obj As New User
            obj.OrderBy = " Order by groupname"
            ddlgroup.DataSource = obj.GetGroup(True)
            ddlgroup.DataBind()
            obj.Dispose()

        End Sub
        Private Sub getValues()
            Dim obj As New User
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common


            obj.WhereClause = " where userid =" & Request.QueryString("id")
            Dim itm As New UserCollection
            itm = obj.GetUserInfo()

            txtuser.Text = itm(0).username

            Dim val As Integer
            val = itm(0).IsMobileUser

            If val = -1 Then
                Me.ChkIsMobileUser.Checked = True
            Else
                Me.ChkIsMobileUser.Checked = False
            End If

            val = itm(0).IsApplicationUser
            If val = -1 Then
                Me.ChkIsApplicationUser.Checked = True
            Else
                Me.ChkIsApplicationUser.Checked = False
            End If
            If Not ddlAgency.Items.FindByValue(itm(0).agencyid) Is Nothing Then
                ddlAgency.SelectedValue = ddlAgency.Items.FindByValue(itm(0).agencyid).Value
            End If
            If Not ddlgroup.Items.FindByValue(itm(0).groupid) Is Nothing Then
                ddlgroup.Items.FindByValue(itm(0).groupid).Selected = True
            End If

            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If
            Call BindEmployee(itm(0).branchid)
            If Not ddlemp.Items.FindItemByValue(itm(0).empid) Is Nothing Then
                ddlemp.Items.FindItemByValue(itm(0).empid).Selected = True
            End If
            ddlAgency.Enabled = False
            ddlemp.Enabled = False
            ddlbranch.Enabled = False

        End Sub
        Private Sub bindbranch()
            Dim obj As New BrinksArya.BusinessLogicLayer.Branch
            If ddlAgency.SelectedItem.Value <= 1 Then
                obj.WhereClause = ""
            Else
                obj.WhereClause = " where agencyid=" & ddlAgency.SelectedItem.Value
                obj.OrderBy = " Order by branchname"
                ddlbranch.DataSource = obj.GetbranchAgency(True)
                ddlbranch.DataBind()
                obj.Dispose()
                Return
            End If
            obj.OrderBy = " Order by branchname"
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()

        End Sub
        Private Sub BindEmployee(ByVal Branchid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            obj.OrderBy = " Order by fname"
            If ddlAgency.SelectedItem.Value <= 1 Then
                obj.WhereClause = " where statusid=36 and branchid=" & Branchid
            Else
                obj.WhereClause = " where statusid=36 and branchid=" & Branchid & " and agencyid=" & ddlAgency.SelectedItem.Value
            End If
            ddlemp.DataSource = obj.Getbranchemployees(True)
            ddlemp.DataBind()
            obj.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('../balcat/userbranch.aspx');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('UserInfo.aspx');")
            End If

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New User
            Dim jscript As String = ""
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            If Page.IsValid = True Then
                Try
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        If Request.QueryString("flg") = 1 Then
                            obj.agencyid = ddlAgency.SelectedItem.Value
                            obj.BranchId = ddlbranch.SelectedItem.Value
                            obj.groupid = ddlgroup.SelectedItem.Value
                            obj.EmpId = ddlemp.SelectedItem.Value
                            obj.UserName = Trim(txtuser.Text)
                            obj.password = Trim(txtpwd.Text)
                            obj.branchids = ddlbranch.SelectedItem.Value
                            obj.AddedBy = Session("UserId")
                            'Dim SqlQuery As String = "select isgadenabled from t_usermst where username =  '" & obj.UserName & "'"
                            'Dim isgadinabled As String = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)



                            If Me.ChkIsApplicationUser.Checked = True Then
                                Dim isgaduser As Integer = AuthenticateUser(obj.UserName)

                                If isgaduser = 1 Then
                                    obj.IsApplicationUser = 1
                                Else
                                    jscript = "<script language=JavaScript>alert('User is not GAD user.')</script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                End If
                            End If

                         

                            If Me.ChkIsMobileUser.Checked = True Then
                                obj.IsMobileUser = 1
                                'regularexppass.Enabled = True
                                'rfvpwd.Enabled = True
                                'txtpwd.Enabled = True
                                'txtpwd.Visible = True
                                'rfvpwd.EnableClientScript = True
                                'regularexppass.EnableClientScript = True
                            Else
                                obj.IsMobileUser = 0
                                'regularexppass.Enabled = False
                                'rfvpwd.Enabled = False
                                'txtpwd.Enabled = False
                                'txtpwd.Visible = False
                                'rfvpwd.EnableClientScript = False
                                'regularexppass.EnableClientScript = False
                            End If

                            Validation()
                            If UpdateFlag = True Then
                                If obj.Save() >= 0 Then
                                    lblmessage.Text = REC_ADDED
                                Else
                                    lblmessage.Text = REC_EXISTS
                                End If
                            Else
                                lblmessage.Text = Select_Validation
                            End If


                        ElseIf Request.QueryString("flg") = 2 Then
                            obj.UserId = Request.QueryString("id")
                            obj.agencyid = ddlAgency.SelectedItem.Value
                            obj.BranchId = ddlbranch.SelectedItem.Value
                            obj.groupid = ddlgroup.SelectedItem.Value
                            obj.UserName = Trim(txtuser.Text)
                            obj.password = Trim(txtpwd.Text)
                            obj.branchids = ddlbranch.SelectedItem.Value
                            obj.AddedBy = Session("UserId")
                            If Me.ChkIsApplicationUser.Checked = True Then
                                Dim isgaduser As Integer = AuthenticateUser(obj.UserName)

                                If isgaduser = 1 Then
                                    obj.IsApplicationUser = 1
                                Else
                                    jscript = "<script language=JavaScript>alert('User is not GAD user.')</script>"
                                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                    Exit Sub
                                End If
                            End If
                            'If Me.ChkIsApplicationUser.Checked = True Then
                            '    obj.IsApplicationUser = 1
                            'Else
                            '    obj.IsApplicationUser = 0
                            'End If

                            If Me.ChkIsMobileUser.Checked = True Then
                                obj.IsMobileUser = 1
                            Else
                                obj.IsMobileUser = 0
                            End If
                            Validation()
                            If UpdateFlag = True Then
                                If obj.Edit() >= 0 Then
                                    lblmessage.Text = REC_MODIDIED
                                End If
                            Else
                                lblmessage.Text = Select_Validation
                            End If

                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                End Try
            End If
        End Sub

        Public Sub Validation()
            If Me.ChkIsApplicationUser.Checked = False And Me.ChkIsMobileUser.Checked = False Then
                UpdateFlag = False
            Else
                UpdateFlag = True
            End If
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            BindEmployee(ddlbranch.SelectedItem.Value.Trim)
        End Sub

        Protected Sub ddlAgency_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAgency.SelectedIndexChanged
            Call bindbranch()
        End Sub

        Protected Sub ChkIsApplicationUser_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkIsApplicationUser.CheckedChanged

            If ChkIsApplicationUser.Checked = True Then
                regularexppass.Enabled = False
                rfvpwd.Enabled = False
                txtpwd.Enabled = False
                'txtpwd.Visible = False
                rfvpwd.EnableClientScript = False
                regularexppass.EnableClientScript = False
            Else
                regularexppass.Enabled = True
                rfvpwd.Enabled = True
                txtpwd.Enabled = True
                'txtpwd.Visible = True
                rfvpwd.EnableClientScript = True
                regularexppass.EnableClientScript = True
            End If

        End Sub

        Protected Sub ChkIsMobileUser_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkIsMobileUser.CheckedChanged
            If ChkIsMobileUser.Checked = True And ChkIsApplicationUser.Checked = False Then
                regularexppass.Enabled = True
                rfvpwd.Enabled = True
                txtpwd.Enabled = True
                'txtpwd.Visible = False
                rfvpwd.EnableClientScript = True
                regularexppass.EnableClientScript = True
            ElseIf ChkIsApplicationUser.Checked = True Then
                regularexppass.Enabled = False
                rfvpwd.Enabled = False
                txtpwd.Enabled = False
                'txtpwd.Visible = True
                rfvpwd.EnableClientScript = False
                regularexppass.EnableClientScript = False
            End If
        End Sub
        Public Function AuthenticateUser(ByVal uid As String) As System.Nullable(Of Integer)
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
                    Ret = 1
                Else
                    Ret = 0
                End If
                Return Ret
            Catch ex As Exception
                'Dim jscript As String
                'jscript = "<script language=JavaScript>alert('Invalid user name or password'</script>"
                'RegisterClientScriptBlock("scr", jscript)
                Return 0

            End Try
        End Function

        'Protected Sub ibtnsearch_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles ibtnsearch.Click

        '    If Page.IsValid = True Then
        '        GetUserList(txtuser.Text)
        '    End If

        'End Sub

        Protected Sub dduserinfo_SelectionChanged(sender As Object, e As Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs) Handles dduserinfo.SelectionChanged
            'If dduserinfo.isdr Then
            If String.IsNullOrEmpty(Convert.ToString(dduserinfo.SelectedItem)) = False Then
                txtuser.Text = dduserinfo.SelectedItem.Value
                selectedtext = dduserinfo.SelectedItem.Text
                dduserinfo.DataSource = arruserinfo
                dduserinfo.DataBind()
                dduserinfo.CurrentValue = selectedtext
            End If
           
            'End If

        End Sub

        Protected Sub ibtnsearch_Click(sender As Object, e As System.EventArgs) Handles ibtnsearch.Click
            If Page.IsValid = True Then
                GetUserList(txtuser.Text)
            End If
        End Sub
    End Class

End Namespace
