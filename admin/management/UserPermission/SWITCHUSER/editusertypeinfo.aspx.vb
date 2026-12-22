Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports admin.BrinksArya.BusinessLogicLayer.Collections

Namespace admin
    Public Class editusertypeinfo
        Inherits System.Web.UI.Page
        Protected WithEvents ddluser As System.Web.UI.WebControls.DropDownList
        Protected WithEvents imgnew As System.Web.UI.HtmlControls.HtmlImage
        Protected WithEvents imgnew1 As System.Web.UI.HtmlControls.HtmlImage
        Private ViewFlag As Boolean = True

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
            lbsubmit.Attributes.Add("OnClick", "return CheckB('cblcust','Please select atleast one Customer');")
            lbSave.Attributes.Add("OnClick", "return CheckB('cblcust','Please select atleast one Customer');")
            Try
                Master.Page.Title = " Edit Switch User information"
                If Not IsPostBack Then
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If

                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        lbltitle.Text = "You are adding the  Switch user details"
                        ObjAuthorize.PageName = "CustomerList.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = False
                        Else
                            If (RetVal And 2) / 2 Then
                                lblpwd.Text = "Password" & STAR
                                Call BindGroup()
                                Call BindSwitch()
                                BindEmployee(-1)
                                BindCustomer(-1)
                                lblswitch.Visible = False

                            Else
                                ViewFlag = False
                            End If
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        lbltitle.Text = "You are editing the  Switch user details"
                        ObjAuthorize.PageName = "CustomerList.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = False
                        Else
                            If (RetVal And 4) / 4 Then

                                ' lblpwd.Visible = False
                                'txtpwd.Visible = False
                                Call BindGroup()
                                Call BindSwitch()
                                BindEmployee(-1)
                                BindCustomer(-1)
                                Call getValues()
                                ddlswitch.Visible = False

                            Else
                                ViewFlag = False
                            End If
                        End If
                    End If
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
        Private Sub BindEmployee(ByVal networkid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.networkemp
            obj.WhereClause = " where networkid=" & networkid & " and isdeleted=0"
            obj.OrderBy = " order by networkempname"
            ddlemp.DataSource = obj.Getnetworkemp(True)
            ddlemp.DataBind()
            obj.Dispose()

        End Sub
        Private Sub BindCustomer(ByVal networkid As Integer)
            Dim objcust As New admin.BrinksArya.BusinessLogicLayer.networkemp
            objcust.WhereClause = " where networkid=" & networkid
            cblcust.DataSource = objcust.GetnetworkCustomer(False)
            cblcust.DataBind()
            objcust.Dispose()
        End Sub
        Private Sub BindUser()
            Dim objuser As New User

            ddluser.DataSource = objuser.GetUserType(True)
            ddluser.DataBind()
            objuser.Dispose()

        End Sub

        Private Sub BindGroup()
            Dim obj As New User

            ddlgroup.DataSource = obj.GetGroup(True)
            ddlgroup.DataBind()
            obj.Dispose()

        End Sub
        Private Sub getValues()
            Dim obj As New SwitchUser
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common


            obj.WhereClause = " where userid =" & Request.QueryString("id")
            Dim itm As New SwitchUserInfoCollection
            itm = obj.GetUsertypeInfo()
            Dim datareader As SqlDataReader = obj.GetCustomer()
            
            txtuser.Text = itm(0).username

            If Not ddlgroup.Items.FindByValue(itm(0).groupid) Is Nothing Then
                ddlgroup.Items.FindByValue(itm(0).groupid).Selected = True
            End If
            BindEmployee(itm(0).networkid)
            If Not ddlemp.Items.FindByValue(itm(0).switchempid) Is Nothing Then
                ddlemp.Items.FindByValue(itm(0).switchempid).Selected = True
            End If
            Call BindCustomer(itm(0).networkid)
            While datareader.Read
                str = datareader.Item("customerids")
                If Not str.Equals("") Then
                    ObjCommon.SelectItemInCheckBoxList(cblcust, str)
                End If
            End While

            If Not ddlswitch.Items.FindByValue(itm(0).networkid) Is Nothing Then
                ddlswitch.Items.FindByValue(itm(0).networkid).Selected = True
            End If
            lblswitch.Text = itm(0).networkname

           


        End Sub
        Private Sub BindSwitch()
            Dim objNet As New admin.BrinksArya.BusinessLogicLayer.Network
            objNet.OrderBy = " order by networkname"
            ddlswitch.DataSource = objNet.Getnetwork(True)
            ddlswitch.DataBind()
        End Sub
       
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then

                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('customerlist.aspx');")
            End If
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Sub SubmitValue(ByVal VReturn As Boolean)
            Dim obj As New SwitchUser
            Dim i As Integer
            Dim str As String = ""
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            If Page.IsValid = True Then
                Try
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        For i = 0 To cblcust.Items.Count - 1
                            If (cblcust.Items.Item(i).Selected = True) Then
                                str = str & cblcust.Items.Item(i).Value & ","
                            End If
                        Next
                        obj.Customerids = str.Substring(0, str.Length - 1)
                        If Request.QueryString("flg") = 1 Then
                            obj.switchempid = ddlemp.SelectedItem.Value
                            obj.groupid = ddlgroup.SelectedItem.Value
                            obj.networkid = ddlswitch.SelectedItem.Value
                            obj.UserName = txtuser.Text
                            obj.usertypeid = 4
                            obj.password = txtpwd.Text
                            obj.AddedBy = Session("UserId")
                            If obj.Save() >= 0 Then
                                lblmessage.Text = REC_ADDED
                            Else
                                lblmessage.Text = REC_EXISTS
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then

                            obj.UserId = Request.QueryString("id")
                            obj.switchempid = ddlemp.SelectedItem.Value
                            obj.networkid = ddlswitch.SelectedItem.Value
                            obj.groupid = ddlgroup.SelectedItem.Value
                            obj.usertypeid = 4
                            obj.UserName = txtuser.Text
                            obj.password = txtpwd.Text
                            obj.AddedBy = Session("UserId")
                            If obj.Edit() >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                            End If
                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    If VReturn = True Then
                        Response.Redirect("customerlist.aspx")
                   
                    End If
                End Try
            End If
        End Sub


        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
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
       
        Protected Sub ddlswitch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlswitch.SelectedIndexChanged
            BindEmployee(ddlswitch.SelectedItem.Value)
            BindCustomer(ddlswitch.SelectedItem.Value)
        End Sub
    End Class

End Namespace
