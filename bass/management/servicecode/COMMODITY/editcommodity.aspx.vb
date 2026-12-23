Namespace BASS

    Public Class editcommodity
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean
        Protected WithEvents RequiredFieldValidator1 As System.Web.UI.WebControls.RequiredFieldValidator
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
            Dim RetVal As Integer
            Master.Page.Title = "Edit Commodity"
            'RegisterCloseScript()
            If Not Page.IsPostBack Then
                Try
                    txtcommodity.Focus()

                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("commodity.aspx")

                    Editflg = Request.QueryString("flg")

                    ' Adding new record
                    If RetVal > 0 Then   ' check this code
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Commodity Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Commodity Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                Call GetValues()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewflag = False
                    End If
                Finally

                    If viewflag = False Then Server.Transfer("../../../Blankpage.aspx")
                End Try
            End If
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btncancel.Attributes.Add("onclick", "cancelme('" & Request.QueryString("su") & "');")
            Else
                btncancel.Attributes.Add("onclick", "cancelme('service.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.ComodityCollection
            Dim obj As New BrinksArya.BusinessLogicLayer.Comodity
            Dim id As Integer = Request.QueryString("id")
            obj.WhereClause = "where comodityid = " & id
            itm = obj.GetV_Comodity(False)
            txtcommodity.Text = itm(0).comodity
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
        End Sub
        Private Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click, btnsubmitexit.Click
            Dim obj As New BrinksArya.BusinessLogicLayer.Comodity
            Dim retval As Integer
            If Page.IsValid = True Then
                Editflg = Request.QueryString("flg")
                obj.comodityid = Request.QueryString("id")
                obj.comodity = txtcommodity.Text
                obj.remarks = txtremarks.Text
                obj.addedby = Session("UserId")
                If Editflg = "1" Then
                    retval = obj.Save()
                    If retval > 0 Then
                        lblmessage.Text = REC_ADDED
                    Else
                        lblmessage.Text = REC_EXISTS
                    End If
                End If
                If Editflg = "2" Then
                    retval = obj.Edit()
                    If retval > 0 Then
                        lblmessage.Text = REC_MODIDIED
                    Else
                        lblmessage.Text = REC_EXISTS
                    End If
                End If
                If retval > 0 Then
                    If CType(sender, Button).ID = "btnsubmitexit" Then
                        Server.Transfer("commodity.aspx")
                    End If
                End If
            End If

        End Sub

        Private Sub btncancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btncancel.Click
            Server.Transfer("commodity.aspx")
        End Sub
    End Class

End Namespace
