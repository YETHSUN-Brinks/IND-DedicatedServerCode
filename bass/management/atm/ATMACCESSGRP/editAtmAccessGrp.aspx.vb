Namespace BASS

    Public Class editAtmAccessGrp
        Inherits System.Web.UI.Page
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

            Dim retval As Integer
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    txtaccname.Focus()
                    Master.Page.Title = "Edit Atm Accessories Group"

                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("AtmAccessories.aspx")

                   
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If retval > 0 Then
                        If Editflg = 1 Or Editflg = 3 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You Are adding Accessories Group Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You Are modifying Accessories Group Information"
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
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmAccessGrp
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmAccessGrpColloection
            obj.WhereClause = "where accessoriesgrpid = " & Request.QueryString("id")
            itm = obj.GetAtmAccessGrp(False)
            txtaccdesc.Text = itm(0).description
            txtaccname.Text = itm(0).grpname
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('AtmAccessGrp.aspx');")
            End If
        End Sub
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick, lbsubmit.ServerClick
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmAccessGrp
            If Page.IsValid = True Then
                obj.description = txtaccdesc.Text
                obj.grpname = txtaccname.Text
                obj.remarks = txtremarks.Text
                obj.addedby = Session("userid")
                If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                    If obj.Save() > 0 Then
                        lblmessage.Text = REC_ADDED
                        If (CType(sender, HtmlInputButton).ID = "lbSave") Then
                            Server.Transfer("AtmAccessGrp.aspx")
                        End If
                    Else
                        lblmessage.Text = REC_EXISTS
                    End If
                End If
                If Request.QueryString("flg") = 2 Then
                    obj.accessoriesgrpid = Request.QueryString("id")
                    If obj.Update > 0 Then
                        lblmessage.Text = REC_MODIDIED
                        If (CType(sender, HtmlInputButton).ID = "lbSave") Then
                            Server.Transfer("AtmAccessGrp.aspx")
                        End If
                    Else
                        lblmessage.Text = REC_EXISTS
                    End If
                End If
                obj.Dispose()
            End If
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
