Namespace BASS
    Public Class editatmRejReason
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dval As Integer
#Region " Web Form Designer Generated Code "
        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlbranch As System.Web.UI.WebControls.DropDownList
        'Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        'Protected WithEvents rfvatmmodel As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rangeddlbranch As System.Web.UI.WebControls.RangeValidator


        ' Protected WithEvents txtatmmodelid As System.Web.UI.WebControls.TextBox
        'Protected WithEvents txtatmmodel As System.Web.UI.WebControls.TextBox
        'Protected WithEvents txtiscompusafe As System.Web.UI.WebControls.TextBox

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub
        Protected WithEvents Rbiscompusafeyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Rbiscompusafeno As System.Web.UI.WebControls.RadioButton

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            Dim retval As Integer
            Master.Page.Title = "Edit Reject Reason"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("atmRejReason.aspx")

                    ' Adding new record
                    


                    If retval > 0 Then

                        Me.txtatmReason.Focus()

                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        If Editflg = "3" Then
                            str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                            str1 = str.Substring(3)
                        End If
                        RegisterCloseScript()
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Request.QueryString("status") = 1 Or Request.QueryString("status") = 2 Then
                            Call viewReason()
                        End If
                        If Editflg = 1 Or Editflg = 3 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You Are adding ATM Reject Reason Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You Are modifying ATM Reject Reason Information"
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
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub viewReason()
            Call bindreason()
            Me.lblmsg.Visible = True
            Me.ddlreason.Visible = True
        End Sub
        Sub bindreason()
            Dim objres As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objres.WhereClause = "  where parentid=0 "
            Me.ddlreason.DataSource = objres.Get_atmrejectedreason(False)
            Me.ddlreason.DataBind()

            If Request.QueryString("status") = 2 Then
                Me.ddlreason.ClearSelection()
                Me.ddlreason.Items.FindByValue(Request.QueryString("id")).Selected = True
            End If
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmRejReason.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.RejectedReason
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RejectedReasonCollection
            obj.WhereClause = " where rejectedreasonid = " & Request.QueryString("id")
            itm = obj.Get_atmrejectedreason
            txtatmReason.Text = itm(0).rejectedreason
            txtremarks.Text = itm(0).remarks
            If Request.QueryString("status") = 1 Then
                Me.ddlreason.ClearSelection()
                Me.ddlreason.Items.FindByValue(itm(0).parentid).Selected = True
            End If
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
            Dim ObjAtmRejReason As New BrinksArya.BusinessLogicLayer.RejectedReason
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    ObjAtmRejReason.rejectedreasonid = Request.QueryString("id")
                    If Me.ddlreason.SelectedValue.Equals("") Then
                        ObjAtmRejReason.parentid = 0
                    Else
                        ObjAtmRejReason.parentid = Me.ddlreason.SelectedValue
                    End If
                    ObjAtmRejReason.rejectedreason = txtatmReason.Text
                    ObjAtmRejReason.remarks = txtremarks.Text
                    ObjAtmRejReason.AddedBy = Session("UserId")
                    ObjAtmRejReason.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjAtmRejReason.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjAtmRejReason.Edit()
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
                        ObjAtmRejReason.Dispose()
                        objcommon.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmRejReason.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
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
    End Class
End Namespace
