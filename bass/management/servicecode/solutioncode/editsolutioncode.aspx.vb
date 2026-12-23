'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/21/2005
'Modified By    : VishalSingh
'Modified On    : 09/21/2005
'Path           : /masters/editsolutioncode.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editsolutioncode.aspx.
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

    Public Class editsolutioncode
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit Solution Description"

            Try
                txtSolutioncode.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("solutioncode.aspx")

                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    ' Adding new record
                    If RetVal > 0 Then
                        Me.txtremarks.Attributes.Add("OnkeyUp", "textareaValidation('txtremarks',50);")
                        txtmodifiedby.Text = Session("UserName")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Solution Code Information"
                                Call bindcallclass()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Solution Code Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                Call bindcallclass()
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

                If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Public Sub bindcallclass()

            Dim Objproblemcode As New BASS.BrinksArya.BusinessLogicLayer.callClass
            Objproblemcode.OrderBy = " Order by callclass"
            ddlcallclass.DataSource = Objproblemcode.GetcallClass(True)
            ddlcallclass.DataBind()
            Objproblemcode.Dispose()

        End Sub


        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.solutioncode
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.solutioncodeCollection

            obj.WhereClause = " where solutioncodeid = " & Request.QueryString("id")
            itm = obj.Getsolutioncode()

            txtSolutioncode.Text = itm(0).solutioncode
            txtSolution.Text = itm(0).solution
            txtremarks.Text = itm(0).remarks
            If Not ddlcallclass.Items.FindByValue(itm(0).callclassid) Is Nothing Then
                ddlcallclass.Items.FindByValue(itm(0).callclassid).Selected = True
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
            Dim Objsolutioncode As New BrinksArya.BusinessLogicLayer.solutioncode

            Try
                If Page.IsValid = True Then
                    Objsolutioncode.solutioncodeid = Request.QueryString("id")
                    Objsolutioncode.solutioncode = txtSolutioncode.Text
                    Objsolutioncode.solution = txtSolution.Text
                    Objsolutioncode.Remarks = txtremarks.Text
                    Objsolutioncode.AddedBy = Session("UserId")
                    Objsolutioncode.ModifiedBy = Session("UserId")
                    Objsolutioncode.callclassID = ddlcallclass.SelectedItem.Value

                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = Objsolutioncode.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Objsolutioncode.Edit()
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
                    If VReturn = True Then
                        Objsolutioncode.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("solutioncode.aspx")
                        End If
                    End If
                End If
            End Try


        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('solutioncode.aspx');")
            End If
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
