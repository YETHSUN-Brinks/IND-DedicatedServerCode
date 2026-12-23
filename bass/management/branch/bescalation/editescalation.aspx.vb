'*******************************************************************
'Created By     : VishalSingh
'Created On     : 10/04/2005
'Modified By    : VishalSingh
'Modified On    : 10/04/2005
'Path           : /masters/editauthority.aspx
'Version        : 1.0
'Description    : This is a source code file of UI eeditauthority.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class editescalation
        Inherits System.Web.UI.Page
        Protected WithEvents PagePosition As pagecount
        Protected WithEvents ibsearch As ImageButton
        Private ViewFlag As Boolean = True
        Protected WithEvents lblsearch As New Label
        Private Image_Name As String = Nothing
        Private Image As String
        Private Editflg As String
        Private dval As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvcomboaccess As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txttranslevelid As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtescalationid As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlbranch As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Dropdownlist1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Dropdownlist2 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Dropdownlist3 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Dropdownlist4 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Dropdownlist5 As System.Web.UI.WebControls.DropDownList


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer

            Try
                txtbranchid.Focus()
                Master.Page.Title = "Edit Esclation"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("escalation.aspx")

                  

                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Editflg = "1" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You Are Adding escalation Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You Are Modifying escalation Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call GetValues()
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        ViewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.escalation
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.escalationCollection

            obj.WhereClause = " where escalationid = " & Request.QueryString("id")
            itm = obj.Getescalation()

            txtbranchid.Text = itm(0).branchid
            txtescalationo.Text = itm(0).escalationno
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
            
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objescalation As New BrinksArya.BusinessLogicLayer.escalation
            Dim dval As Integer
            Try
                If Page.IsValid = True Then
                    objescalation.escalationId = Request.QueryString("id")
                    objescalation.branchId = txtbranchid.Text
                    objescalation.escalationno = txtescalationo.Text
                    objescalation.Remarks = txtremarks.Text
                    objescalation.AddedBy = Session("UserId")
                    objescalation.ModifiedBy = Session("UserId")
                    If Request.QueryString("flg") = 1 Then
                        dval = objescalation.Save
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = objescalation.Edit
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
                    objescalation.Dispose()
                    If Request.QueryString("flg") = 3 Then
                        Server.Transfer(str1)
                    Else
                        Server.Transfer("branchescalation.aspx")
                    End If
                End If

            End Try
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            Dim objescalation As New BrinksArya.BusinessLogicLayer.escalation
            Try
                If Page.IsValid = True Then
                    objescalation.escalationId = Request.QueryString("id")
                    objescalation.branchId = txtbranchid.Text
                    objescalation.escalationno = txtescalationo.Text
                    objescalation.Remarks = txtremarks.Text
                    objescalation.AddedBy = Session("UserId")
                    objescalation.ModifiedBy = Session("UserId")
                    If Request.QueryString("flg") = 1 Then
                        dval = objescalation.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            ' Server.Transfer("escalation.aspx")
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If

                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = objescalation.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'Server.Transfer("escalation.aspx")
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
                    objescalation.Dispose()
                    Server.Transfer("escalation.aspx")
                End If
            End Try
        End Sub
        Private Sub txtmodifiedby_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtmodifiedby.TextChanged

        End Sub
    End Class

End Namespace
