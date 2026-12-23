'*******************************************************************
'Created By     : VishalSingh
'Created On     : 10/04/2005
'Modified By    : VishalSingh
'Modified On    : 10/04/2005
'Path           : /masters/editbranchbranchescalation.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editbranchbranchescalation.aspx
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

    Public Class editbranchescalation
        Inherits System.Web.UI.Page
        Protected WithEvents txtbranchid As TextBox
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
            Master.Page.Title = " Edit Rule"
            Try
                ddlbranch.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("branchescalation.aspx")


                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Escalation Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                Call bindbranch()
                                ddlbranch.ClearSelection()
                                'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Escalation Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call bindbranch()
                                ddlbranch.ClearSelection()
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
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
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('branchescalation.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.escalation
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.escalationCollection

            obj.WhereClause = " where escalationid = " & Request.QueryString("id")
            itm = obj.Getescalation()
            ddlbranch.ClearSelection()
            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If
            txtescalationo.Text = itm(0).escalationno
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
            
        End Sub
        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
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
            submitvalue(False)
        End Sub
        Private Sub submitvalue(ByVal rvalue As Boolean)
            If Page.IsValid = True Then
                Dim objescalation As New BrinksArya.BusinessLogicLayer.escalation
                Try
                    If page.IsValid = True Then
                        objescalation.escalationId = Request.QueryString("id")
                        objescalation.branchId = ddlbranch.SelectedItem.Value
                        objescalation.escalationno = txtescalationo.Text
                        objescalation.Remarks = txtremarks.Text
                        objescalation.AddedBy = Session("UserId")
                        objescalation.ModifiedBy = Session("UserId")
                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            dval = objescalation.Save()
                            If dval >= 0 Then
                                lblmessage.Text = REC_ADDED

                            ElseIf dval = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            dval = objescalation.Edit()
                            If dval >= 0 Then
                                lblmessage.Text = REC_MODIDIED

                            End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally

                    If dval >= 0 Then
                        If rvalue = True Then
                            objescalation.Dispose()
                            If Request.QueryString("flg") = 3 Then
                                Server.Transfer(str1)
                            Else
                                Server.Transfer("branchescalation.aspx")
                            End If
                        End If
                    End If

                End Try
            End If
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            submitvalue(True)
        End Sub

        'Dim objescalation As New BrinksArya.BusinessLogicLayer.escalation
        '    objescalation.escalationId = Request.QueryString("id")
        '    objescalation.branchId = ddlbranch.SelectedItem.Value
        '    objescalation.escalationno = txtescalationo.Text
        '    objescalation.Remarks = txtremarks.Text
        '    objescalation.AddedBy = Session("UserId")
        '    objescalation.ModifiedBy = Session("UserId")
        '    If Request.QueryString("flg") = 1 Then
        '        If objescalation.Save() >= 0 Then
        '            lblmessage.Text = REC_ADDED
        '            Server.Transfer("branchescalation.aspx")
        '        ElseIf objescalation.Save() = -1 Then
        '            lblmessage.Text = REC_EXISTS
        '        Else
        '            lblmessage.Text = CONTACT_ADMIN
        '        End If

        '    ElseIf Request.QueryString("flg") = 2 Then
        '        If objescalation.Edit() >= 0 Then
        '            lblmessage.Text = REC_MODIDIED
        '            Server.Transfer("branchescalation.aspx")
        '        ElseIf objescalation.Edit() = -1 Then
        '            lblmessage.Text = REC_EXISTS
        '        Else
        '            lblmessage.Text = CONTACT_ADMIN
        '        End If
        '    End If
        'End Sub
        Private Sub txtmodifiedby_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtmodifiedby.TextChanged

        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e)
        '    ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub
    End Class

End Namespace
