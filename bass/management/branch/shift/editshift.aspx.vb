'*******************************************************************'Created By     : VishalSingh
'Created On     : 
'Modified By    : 
'Modified On    : 410/11/2005
'Path           : /management/branch/shift/editshift.aspx
'Version        : 
'Description    : 
'Copyright      : Binks Arya India Pvt. Ltd.
'*******************************************************************
Imports System.Text


Namespace BASS

    Public Class editshift
        Inherits System.Web.UI.Page
        Private Editflg As String

        Protected WithEvents Rangevalidator1 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rvstarttime As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rvbranch As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rvendtime As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents cvetime As System.Web.UI.WebControls.CompareValidator
        Private viewFlag As Boolean = True
        Dim dval As Integer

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
            'Put user code to initialize the page here
            Dim RetVal As Integer
            Master.Page.Title = " Edit  Shift Details"
            Try
                txtshiftno.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("shift.aspx")


                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        If Request.QueryString("flg") = 3 Then
                            str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                            str1 = str.Substring(3)
                        End If
                        RegisterCloseScript()
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Shift Information"
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) Then
                                lbltitle.Text = "You are modifying Shift Information"
                                Call GetValues()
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
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('shift.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Shift
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.shiftCollection

            obj.WhereClause = " where shiftid = " & Request.QueryString("id")
            itm = obj.Getshift
            txtshiftno.Text = itm(0).shiftno
            txtshift.Text = itm(0).shiftname
            txtstarttime.Text = itm(0).starttime
            txtendtime.Text = itm(0).endtime
            txtremarks.Text = itm(0).remarks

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
            Dim Objshift As New BrinksArya.BusinessLogicLayer.Shift
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    Objshift.shiftId = Request.QueryString("id")
                    Objshift.shiftno = txtshiftno.Text
                    Objshift.Shiftname = txtshift.Text
                    Objshift.Starttime = txtstarttime.Text
                    Objshift.Endtime = txtendtime.Text
                    Objshift.Remarks = txtremarks.Text
                    Objshift.AddedBy = Session("UserId")
                    Objshift.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Objshift.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                           
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Objshift.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            
                        ElseIf dval = -2 Then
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
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("shift.aspx")
                        End If
                    End If
                End If
                Objshift.Dispose()
                objcommon.Dispose()
               
            End Try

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
