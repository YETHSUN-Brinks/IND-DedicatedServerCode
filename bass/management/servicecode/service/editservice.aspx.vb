
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class editservice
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

            Master.Page.Title = "Edit Service offered"
            Try

                txtservicetype.Focus()
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    BindServiceGroup()
                    BindActivity()
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("service.aspx")

                    ' Adding new record
                    If RetVal > 0 Then
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Service Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                viewflag = True
                                rdbno.Checked = True
                                rdbotcno.Checked = True
                                Me.rdoCbrRequiredNo.Checked = True
                            Else
                                viewflag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Service Information"
                                rdbno.Checked = False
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
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & Request.QueryString("su") & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('service.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.servicetypecollection
            Try
                obj.WhereClause = " where servicetypeid = " & Request.QueryString("id")
                itm = obj.Getservicetype()
                txtservicetype.Text = itm(0).servicetype
                ddlservicegrp.Items.FindByValue(itm(0).servicesubgroupid).Selected = True
                'ddlActivity.Items.FindByValue(itm(0).activitycode).Selected = True
                'IIf(itm(0).activitycode = "0", 0, ddlActivity.Items.FindByValue(itm(0).activitycode).Selected = True)
                If Not ddlActivity.Items.FindByValue(itm(0).activityid) Is Nothing Then
                    ddlActivity.Items.FindByValue(itm(0).activityid).Selected = True
                Else
                    ddlActivity.ClearSelection()
                End If
                txtremarks.Text = itm(0).remarks
                If itm(0).[operator] Then
                    rbplus.Checked = True
                Else
                    rbminus.Checked = True
                End If
                If itm(0).[isamtrequired] Then
                    rdbyes.Checked = True
                Else
                    rdbno.Checked = True
                End If
                If itm(0).isotccloserequired Then
                    rdbotcyes.Checked = True
                Else
                    rdbotcno.Checked = True
                End If

                If itm(0).iscbrrequired Then
                    Me.rdoCbrRequiredYes.Checked = True
                Else
                    Me.rdoCbrRequiredNo.Checked = True
                End If

                txtservicetime.Text = Convert.ToString(itm(0).servicetime)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                itm = Nothing
            End Try
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objservicetype As New BrinksArya.BusinessLogicLayer.servicetype


            Try
                If Page.IsValid = True Then
                    Objservicetype.servicetypeid = Request.QueryString("id")
                    Objservicetype.servicetype = txtservicetype.Text
                    Objservicetype.servicesubgroupid = ddlservicegrp.SelectedItem.Value
                    Objservicetype.ActivityId = ddlActivity.SelectedItem.Value

                    If rbplus.Checked = True Then
                        Objservicetype.[Operator] = 1
                    Else
                        Objservicetype.[Operator] = 0
                    End If
                    If rdbyes.Checked = True Then
                        Objservicetype.isamtrequired = 1
                    Else
                        Objservicetype.isamtrequired = 0
                    End If
                    If rdbotcyes.Checked = True Then
                        Objservicetype.isotccloserequired = 1
                    Else
                        Objservicetype.isotccloserequired = 0
                    End If
                    Objservicetype.remarks = txtremarks.Text
                    Objservicetype.AddedBy = Session("UserId")
                    Objservicetype.ModifiedBy = Session("UserId")
                    If txtservicetime.Text = "" Then
                        Objservicetype.servicetime = 0
                    Else
                        Objservicetype.servicetime = Convert.ToInt32(txtservicetime.Text)
                    End If

                    If Me.rdoCbrRequiredYes.Checked = True Then
                        Objservicetype.isCbrRequired = 1
                    Else
                        Objservicetype.isCbrRequired = 0
                    End If

                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Then
                        dval = Objservicetype.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Objservicetype.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("service.aspx")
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
                        Objservicetype.Dispose()
                        Server.Transfer("service.aspx")
                    End If
                End If
                Objservicetype.Dispose()
            End Try

        End Sub
        Sub BindServiceGroup()
            Dim OjbSG As New BASS.BrinksArya.BusinessLogicLayer.ServiceSubGroup
            OjbSG.OrderBy = " Order by servicesubgroup"
            ddlservicegrp.DataSource = OjbSG.Getservicesubgroup(True)
            ddlservicegrp.DataBind()
            OjbSG.Dispose()
        End Sub

        Sub BindActivity()
            Dim ObjAct As New BASS.BrinksArya.BusinessLogicLayer.Activity
            'Get_Activity(True)
            ObjAct.OrderBy = " Order by activityname"
            ddlActivity.DataSource = ObjAct.GetActivity(True)
            ddlActivity.DataBind()
            ObjAct.Dispose()
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
			Server.Transfer("../../../Blankpage.aspx")
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex)
			Server.Transfer("../../../Blankpage.aspx")
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

    End Class

End Namespace


