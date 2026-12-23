Namespace BASS

    Public Class editAtmAccessories
        Inherits System.Web.UI.Page
        Dim dval As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Textbox1 As System.Web.UI.WebControls.TextBox
        Private viewFlag As Boolean
        Private Editflg As String
        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Master.Page.Title = "Edit ATM Accessories"
            Dim retval As Integer
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then

                    Me.txtaccname.Focus()
                    ' Adding new record
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("AtmAccessories.aspx")
                    txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                    RegisterCloseScript()
                    Call BindGroup()
                    If retval > 0 Then
                        If Editflg = 1 Or Editflg = 3 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You Are adding Accessories Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You Are modifying Accessories Information"
                                Call GetValues()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewFlag = False
                    End If
                    If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally


            End Try
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmAccessories
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmAccessoriesColloection
            obj.WhereClause = "where accessoriesid = " & Request.QueryString("id")
            itm = obj.GetT_AtmAccessories(False)
            txtaccdesc.Text = itm(0).description
            txtaccname.Text = itm(0).name
            txtremarks.Text = itm(0).remarks

            If Not ddlgroup.Items.FindByValue(itm(0).accessoriesgrpid) Is Nothing Then
                ddlgroup.Items.FindByValue(itm(0).accessoriesgrpid).Selected = True
            End If

            obj.Dispose()
            itm = Nothing
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('AtmAccessories.aspx');")
            End If
        End Sub
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick, lbsubmit.ServerClick
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmAccessories
            If Page.IsValid = True Then
                obj.description = txtaccdesc.Text
                obj.name = txtaccname.Text
                obj.remarks = txtremarks.Text
                obj.addedby = Session("userid")
                obj.accessoriesgrpid = ddlgroup.SelectedItem.Value
                If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                    dval = obj.Save()
                    If dval > 0 Then
                        lblmessage.Text = REC_ADDED
                        If (CType(sender, HtmlInputButton).ID = "lbSave") Then
                            Server.Transfer("AtmAccessories.aspx")
                        End If
                    Else
                        lblmessage.Text = REC_EXISTS
                    End If
                End If
                If Request.QueryString("flg") = 2 Then
                    obj.accessoriesid = Request.QueryString("id")
                    dval = obj.Update
                    If dval > 0 Then
                        lblmessage.Text = REC_MODIDIED
                        If (CType(sender, HtmlInputButton).ID = "lbSave") Then
                            Server.Transfer("AtmAccessories.aspx")
                        End If
                    Else
                        lblmessage.Text = REC_EXISTS
                    End If
                End If
                obj.Dispose()
            End If
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Sub BindGroup()
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmAccessGrp
            obj.OrderBy = " Order by grpname"
            ddlgroup.DataSource = obj.GetAtmAccessGrp(True)
            ddlgroup.DataBind()
            obj.Dispose()
        End Sub


    End Class

End Namespace
