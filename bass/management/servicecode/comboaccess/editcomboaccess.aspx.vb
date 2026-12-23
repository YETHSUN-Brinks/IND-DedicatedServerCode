
'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/14/2005
'Modified By    : VishalSingh
'Modified On    : 09/14/2005
'Path           : /masters/branch.aspx
'Version        : 1.0
'Description    : This is a source code file of UI branch.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class editcomboaccess
        Inherits System.Web.UI.Page
        Private Editflg As String
        Dim dval As Integer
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


            Try
                txtcombo.Focus()
                Master.Page.Title = " Edit Combo access"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    If Editflg = "1" Then

                        lbltitle.Text = "You are adding Combo Access Information"

                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        'Mdifying existing record
                    ElseIf Editflg = "2" Then
                        lbltitle.Text = "You are modifying Combo Access Information"
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        Call GetValues()
                    End If
                    txtmodifiedon.Text = Now
                End If
            Catch er As Exception
                Call TrapError(er)
            End Try
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.comboaaccess
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.comboaaccessCollection
            obj.WhereClause = " where comboid = " & Request.QueryString("id")
            itm = obj.Getcombo()

            txtcombo.Text = itm(0).combo
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub



        Private Sub SubmitValue(ByVal VReturn As Boolean)

            Dim Objcombo As New BrinksArya.BusinessLogicLayer.comboaaccess
            Try
                If Page.IsValid = True Then
                    Objcombo.comboId = Request.QueryString("id")
                    Objcombo.combo = txtcombo.Text
                    Objcombo.Remarks = txtremarks.Text
                    Objcombo.AddedBy = Session("UserId")
                    Objcombo.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Then
                        dval = Objcombo.Save
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Objcombo.Edit
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        Server.Transfer("comboaaccess.aspx")
                    End If
                End If
            End Try
        End Sub

        'Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        '    Dim Objcombo As New BrinksArya.BusinessLogicLayer.comboaaccess
        '    Objcombo.comboId = Request.QueryString("id")
        '    Objcombo.combo = txtcombo.Text
        '    Objcombo.Remarks = txtremarks.Text
        '    Objcombo.AddedBy = Session("UserId")
        '    Objcombo.ModifiedBy = Session("UserId")
        '    If Request.QueryString("flg") = 1 Then
        '        If Objcombo.Save() >= 0 Then
        '            lblmessage.Text = REC_ADDED
        '        ElseIf Objcombo.Save() = -1 Then
        '            lblmessage.Text = REC_EXISTS
        '        Else
        '            lblmessage.Text = CONTACT_ADMIN
        '        End If
        '    ElseIf Request.QueryString("flg") = 2 Then

        '        If Objcombo.Edit() >= 0 Then
        '            lblmessage.Text = REC_MODIDIED
        '        ElseIf Objcombo.Edit() = -1 Then
        '            lblmessage.Text = REC_EXISTS
        '        Else
        '            lblmessage.Text = CONTACT_ADMIN
        '        End If
        '    End If

        'End Sub
        'Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
        '    Dim Objcombo As New BrinksArya.BusinessLogicLayer.comboaaccess
        '    Objcombo.comboId = Request.QueryString("id")
        '    Objcombo.combo = txtcombo.Text
        '    Objcombo.Remarks = txtremarks.Text
        '    Objcombo.AddedBy = Session("UserId")
        '    Objcombo.ModifiedBy = Session("UserId")
        '    If Request.QueryString("flg") = 1 Then
        '        If Objcombo.Save() >= 0 Then
        '            lblmessage.Text = REC_ADDED
        '            Server.Transfer("comboaaccess.aspx")
        '        ElseIf Objcombo.Save() = -1 Then
        '            lblmessage.Text = REC_EXISTS
        '        Else
        '            lblmessage.Text = CONTACT_ADMIN
        '        End If

        '    ElseIf Request.QueryString("flg") = 2 Then
        '        If Objcombo.Edit() >= 0 Then
        '            lblmessage.Text = REC_MODIDIED
        '            Server.Transfer("comboaaccess.aspx")
        '        ElseIf Objcombo.Edit() = -1 Then
        '            lblmessage.Text = REC_EXISTS
        '        Else
        '            lblmessage.Text = CONTACT_ADMIN
        '        End If

        '    End If

        'End Sub

        Private Sub txtmodifiedby_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtmodifiedby.TextChanged

        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace



