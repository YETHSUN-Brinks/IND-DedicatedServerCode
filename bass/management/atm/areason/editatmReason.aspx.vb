Namespace BASS

    Public Class editatmReason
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
            Master.Page.Title = "Edit Movement Reason"
            Dim retval As Integer
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("atmReason.aspx")

                    
                    If retval > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You Are adding ATM Reason Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You Are modifying ATM Reason Information"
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
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmReason.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.atmReason
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmReasonCollection
            Try
                obj.WhereClause = " where Reasonid = " & Request.QueryString("id")
                itm = obj.Get_atmReason
                txtatmReason.Text = itm(0).Reason
                txtremarks.Text = itm(0).remarks
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjAtmReason As New BrinksArya.BusinessLogicLayer.atmReason
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    ObjAtmReason.reasonid = Request.QueryString("id")
                    ObjAtmReason.reason = txtatmReason.Text
                    'If ddlbranch.SelectedValue.ToString <> 0 Then ObjAtmReason.branchid = ddlbranch.SelectedValue.ToString
                    ObjAtmReason.remarks = txtremarks.Text
                    ObjAtmReason.AddedBy = Session("UserId")
                    ObjAtmReason.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjAtmReason.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            'If VReturn = True Then
                            '    Server.Transfer("atmReason.aspx")
                            'End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjAtmReason.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("atmReason.aspx")
                            'End If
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
                        ObjAtmReason.Dispose()
                        objcommon.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmReason.aspx")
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
