Namespace BASS

    Public Class rejectemp
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer

#Region " Web Form Designer Generated Code "
        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtatmlandmark As System.Web.UI.WebControls.TextBox
        'Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        'Protected WithEvents rfvatmmodel As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvatmmodel As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtatmEntrance As System.Web.UI.WebControls.TextBox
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

            Dim retval As Integer


            Try

                Master.Page.Title = "Reject Employee"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))

                If Not Page.IsPostBack Then
                    retval = 15
                    RegisterCloseScript()
                    If retval > 0 Then
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = Now
                        If Editflg = 1 Or Editflg = 3 Then
                            If (retval And 2) / 2 Then
                                'Call bindrejectreason()
                                Call bindReason(0, ddlreasons)
                                Call bindReason(-1, ddlreason)
                                lbltitle.Text = "You Are adding Employee Reject Information"
                                lblempname.Text = Request.QueryString("empname")
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You Are modifying Employee Reject Information"

                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                    Else
                        viewflag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If (viewflag = False) Then Server.Transfer("../../../blankpage.aspx")
            End Try
        End Sub
        Sub bindReason(ByVal parentid As Integer, ByVal objddl As DropDownList)
            Dim objrej As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objrej.WhereClause = " where parentid =" & parentid
            objddl.DataSource = objrej.Get_atmrejectedreason(True)
            objddl.DataBind()

            objrej.Dispose()
        End Sub
        Private Sub bindrejectreason()
            Dim objrejreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason

            'ddlrejectreason.DataSource = objrejreason.Get_atmrejectedreason(True)
            'ddlrejectreason.DataBind()
            'ddlrejectreason.Dispose()
            
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                'btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
                btnclose.Attributes.Add("onclick", "cancelme('" & Request.QueryString("hidpath") & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('branchemployees.aspx');")
            End If
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError
        Private Sub ddlreasons_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlreasons.SelectedIndexChanged
            If Me.ddlreasons.SelectedValue = 0 Then
                Call bindReason(-1, ddlreason)
            Else
                Call bindReason(Me.ddlreasons.SelectedValue, ddlreason)
            End If

        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If page.IsValid = True Then
                    Obj.employeeid = Request.QueryString("id")
                    Obj.isrejectedid = Me.ddlreason.SelectedValue 'ddlrejectreason.SelectedItem.Value
                    Obj.Remarks = txtremarks.Text
                    Obj.AddedBy = Session("UserId")
                    Obj.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = Obj.EmpReject()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcommon.UpdateEMPXml()
                objcommon.UpdateEMPApproveXml()
                If dVal >= 0 Then
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Response.Redirect(Request.QueryString("hidpath"))
                        Else
                            Response.Redirect("branchemployees.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub




    End Class

End Namespace
