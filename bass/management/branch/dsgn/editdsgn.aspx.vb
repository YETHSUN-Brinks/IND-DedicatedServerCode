Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Namespace BASS

    Public Class editdsgn
        Inherits System.Web.UI.Page
        Dim dval As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator

        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcity As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlstate As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator3 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator4 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator10 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator11 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator12 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator13 As System.Web.UI.WebControls.RequiredFieldValidator


        Protected WithEvents rbanqyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbanqno As System.Web.UI.WebControls.RadioButton

        Protected WithEvents Rfvauthoritycode As System.Web.UI.WebControls.RequiredFieldValidator
        Private Image As String
        Private Editflg As String
        Protected WithEvents PagePosition As pagecount
        Protected WithEvents ibsearch As ImageButton
        Private ViewFlag As Boolean = True
        Protected WithEvents lblsearch As New Label
        Private Image_Name As String = Nothing
        Protected WithEvents rvddlcity As System.Web.UI.WebControls.RangeValidator

        Private designerPlaceholderDeclaration As System.Object
        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Public Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim RetValue As Integer
            Master.Page.Title = " Edit Designation"
            Try

                ddldesg.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                'Me.lbsubmit.Attributes.Add("onclick", "return ValidationCheck();")
                'Me.lbSave.Attributes.Add("onclick", "return ValidationCheck();")
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("dsgn.aspx")

                    If RetValue > 0 Then
                        bindddl()
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        'ddldesg.ClearSelection()
                        'ddldesg.Items.FindByValue(Session("employeetypeid")).Selected = True
                        If Request.QueryString("flg") = 3 Then
                            str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                            str1 = str.Substring(3)
                        End If
                        RegistercloseScript()
                        If Request.QueryString("status") = 1 Or Request.QueryString("status") = 2 Then
                            Call viewddl()
                        End If
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetValue And 2) / 2 Then
                                lbltitle.Text = "You are adding Designation Information"

                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME

                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If

                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetValue And 4) / 4 Then
                                bindddl()
                                lbltitle.Text = "You are modifying Sub designation Information"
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
        Sub viewddl()
            Call bindddl()
            Me.lblmsg.Visible = True
            Me.rgvalid.Enabled = True
            Me.rgvalid.Visible = True
            Me.ddldesg.Visible = True
        End Sub
        Sub RegistercloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('dsgn.aspx');")
            End If
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Designation
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.dsgnCollection
            obj.WhereClause = " where employeetypeid = " & Request.QueryString("id")
            itm = obj.Getdesignation
            Me.txtsubdesg.Text = itm(0).employeetype
            txtremarks.Text = itm(0).remarks
            If Request.QueryString("status") = 1 Then
                Me.ddldesg.ClearSelection()
                Me.ddldesg.Items.FindByValue(itm(0).parentid).Selected = True
            End If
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
            SubmitValue(False)

        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Sub SubmitValue(ByVal VReturn As Boolean)

            Dim obj As New BrinksArya.BusinessLogicLayer.Designation
            Try
                If Page.IsValid = True Then
                    obj.employeetypeid = Request.QueryString("id")
                    If Me.ddldesg.SelectedValue.Equals("") Then
                        obj.parentid = 0
                    Else
                        obj.parentid = Me.ddldesg.SelectedValue
                    End If
                    obj.Employeetype = Me.txtsubdesg.Text
                    obj.Remarks = txtremarks.Text
                    obj.AddedBy = Session("UserId")
                    obj.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = obj.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = obj.Edit()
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
                        obj.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("dsgn.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        Sub bindddl()

            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            obj.WhereClause = "  where parentid=0 "
            Me.ddldesg.DataSource = obj.Getdesignation(True)
            Me.ddldesg.DataBind()

            If Request.QueryString("status") = 2 Then
                Me.ddldesg.ClearSelection()
                Me.ddldesg.Items.FindByValue(Request.QueryString("id")).Selected = True
            End If

            obj.Dispose()
        End Sub
        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            ddldesg.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad
    End Class
End Namespace
