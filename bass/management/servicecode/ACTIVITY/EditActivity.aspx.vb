
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class EditActivity
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dval As Integer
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
            Dim RetVal As Integer


            Try
                'TxtActivityCode.Attributes.Add("OnKeypress", ONLY_NUMBER)
                ''''''''''''''''txtservicegrp.Focus()
                Master.Page.Title = " Edit Activity "
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    'BindLob()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("servicegrp.aspx")

                    ' Adding new record
                    If RetVal > 0 Then
                        'txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Activity Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Activity Information"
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
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewflag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Activity
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.ActivityCollection

            obj.WhereClause = " where activityid = " & Request.QueryString("id")
            itm = obj.GetActivity(True)
            TxtActivityCode.Text = itm(1).activitycode
            TxtActivityName.Text = itm(1).activityname
            txtremarks.Text = itm(1).remarks
            TxtActivityId.Text = itm(1).activityid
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
            'Dim Objservicegroup As New BrinksArya.BusinessLogicLayer.ServiceGroup
            Dim Obj As New BrinksArya.BusinessLogicLayer.Activity

            Try
                If Page.IsValid = True Then
                    Obj.ActivityCode = Request.QueryString("id")
                    'Objservicegroup.servicegroup = txtservicegrp.Text
                    Obj.ActivityCode = TxtActivityCode.Text
                    Obj.ActivityName = TxtActivityName.Text
                    Obj.Activityid = IIf(TxtActivityId.Text = "", 0, TxtActivityId.Text)
                    Obj.remarks = txtremarks.Text
                    Obj.AddedBy = Session("UserId")
                    Obj.ModifiedBy = Session("UserId")
                    'Objservicegroup.lobid = ddllob.SelectedItem.Value.Trim
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Obj.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Obj.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("servicegrp.aspx")
                            'End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                If ex.Message.Contains("Violation of UNIQUE KEY constraint 'Unique_activitycode") Then
                    lblmessage.Text = REC_EXISTS
                Else
                    Call TrapError(ex)
                End If

            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        Obj.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("Activity.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        'Sub BindLob()
        '    Dim OjbSG As New BASS.BrinksArya.BusinessLogicLayer.Lob
        '    'ddllob.DataSource = OjbSG.GetLob(True)
        '    'ddllob.DataBind()
        '    OjbSG.Dispose()
        'End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('Activity.aspx');")
            End If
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


