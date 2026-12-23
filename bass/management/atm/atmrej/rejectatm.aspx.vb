Namespace BASS
    Public Class rejectatm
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
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Reject Atm"
                    Me.ddlrejectreason.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("rejectatm.aspx")

                    'If Editflg = 3 Then
                    '    str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                    '    str1 = str.Substring(3)
                    'End If
                    RegisterCloseScript()
                    ' Adding new record                
                    If retval > 0 Then
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = Now
                        If Editflg = 1 Or Editflg = 3 Then
                            If (retval And 2) / 2 Then
                                Call bindrejectreason()
                                lbltitle.Text = "You Are adding ATM Reject Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You Are modifying ATM Reject Information"
                                Call GetValues()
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
        Sub bindrejectreason()
            Dim objrejreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objrejreason.WhereClause = "where parentid = 2 "
            ddlrejectreason.DataSource = objrejreason.Get_atmrejectedreason(True)
            ddlrejectreason.DataBind()
            objrejreason.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & Request.QueryString("hidpath") & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmHandedover.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.atmEntrance
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmEntranceCollection
            obj.WhereClause = " where atmEntranceid = " & Request.QueryString("id")
            itm = obj.Get_atmEntranceData
            txtatmEntrance.Text = itm(0).atmEntrance
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            dVal = -1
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
            Server.Transfer(ERROR_PAGE)
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer(ERROR_PAGE)
        End Sub 'TrapError

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objrejreason As New BrinksArya.BusinessLogicLayer.RejectedReason
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    Objrejreason.atmdetailid = Request.QueryString("id")
                    Objrejreason.rejectedreasonid = ddlrejectreason.SelectedItem.Value
                    Objrejreason.rejectedreason = ddlrejectreason.SelectedItem.Text
                    Objrejreason.remarks = txtremarks.Text
                    Objrejreason.AddedBy = Session("UserId")
                    Objrejreason.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        If Request.QueryString("statusid") = 5 Then
                            dVal = Objrejreason.RejectTransfer
                        Else
                            dVal = Objrejreason.Reject()
                        End If

                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED

                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Objrejreason.Edit()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED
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
                If dVal >= 0 Then
                    Dim obj As New BrinksArya.BusinessLogicLayer.Common
                    obj.UpdateXml()
                    obj.Dispose()
                    Objrejreason.Dispose()
                    objcommon.Dispose()
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Response.Redirect("atmrej.aspx")
                        Else
                            Response.Redirect("atmrej.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
    End Class
End Namespace
