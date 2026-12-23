'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/16/2005
'Modified By    : VishalSingh
'Modified On    : 09/16/2005
'Path           : /masters/editstatus.aspx
'Version        : 1.0
'Description    : This is a source code file of UI branch.aspx.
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



    Public Class editstatus
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer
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

            Master.Page.Title = " Edit Status"
            Try
                txtstatusname.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("status.aspx")

                    bindstatus()
                    ' Adding new record
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding status information"
                                txtmodifiedby.Text = Session("UserName")
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying status information"
                                txtmodifiedby.Text = Session("UserName")
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                viewflag = True
                                Call GetValues()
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

                If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try


        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('status.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.status
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.StatusCollection
            Try
                obj.WhereClause = " where statusid = " & Request.QueryString("id")
                itm = obj.Getallstatus
                txtstatusname.Text = itm(0).statusname
                txtremarks.Text = itm(0).remarks
                txtstatusid.Text = itm(0).statusid
                ddlstatus.Items.FindByValue(itm(0).parentid).Selected = True
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                itm = Nothing
            End Try
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            submitvalue(False)
        End Sub
        Private Sub submitvalue(ByVal rvalue As Boolean)
            Dim Objstatus As New BrinksArya.BusinessLogicLayer.status

            Try
                If Page.IsValid = True Then
                    Objstatus.statusid = txtstatusid.Text.Trim
                    Objstatus.statusname = txtstatusname.Text
                    Objstatus.parentid = ddlstatus.SelectedItem.Value.Trim
                    Objstatus.Remarks = txtremarks.Text
                    Objstatus.AddedBy = Session("UserId")
                    Objstatus.ModifiedBy = Session("UserId")
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = Objstatus.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Objstatus.Edit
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
                    If rvalue = True Then
                        Objstatus.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("status.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsave.ServerClick
            submitvalue(True)
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
			Server.Transfer("../../../Blankpage.aspx")
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
			Server.Transfer("../../../Blankpage.aspx")
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Public Sub bindstatus()
            Dim Objstatus As New BASS.BrinksArya.BusinessLogicLayer.status
            Objstatus.WhereClause = " where  parentid=0"
            ddlstatus.DataSource = Objstatus.Getallstatus(True)
            ddlstatus.DataBind()
            Objstatus.Dispose()
        End Sub
    End Class

End Namespace

