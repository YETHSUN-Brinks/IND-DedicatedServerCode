'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/21/2005
'Modified By    : Tejaswini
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

    Public Class editBASwtSoluC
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
        Protected WithEvents txtSolutioncode As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvSolution As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtSolution As System.Web.UI.WebControls.TextBox
        Protected WithEvents Rfvsolutioncode As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit BAIPL Switch Solution Integration"
            Try
                ddlswitch.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("BASwtSolutionCode.aspx")

                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        Me.ddlBASolC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlswitch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlSwtSolC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding BA Switch Solution Code Information"
                                txtmodifiedby.Text = Session("UserName")
                                Call BindNetwork()
                                Call BindSwtSolution(0)
                                Call BindSolution()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying BA switch Solution Code Information"
                                txtmodifiedby.Text = Session("UserName")
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                Call BindNetwork()
                                Call BindSolution()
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
        Private Sub BindNetwork()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Network

            Try
                obj.OrderBy = " Order by networkname"
                ddlswitch.DataSource = obj.Getnetwork(True)
                ddlswitch.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Private Sub BindSwtSolution(ByVal networkid As Integer)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.NetworkSolutionCode
            Try
                obj.OrderBy = " Order by solution"
                obj.WhereClause = " where networkid = " & networkid
                ddlSwtSolC.DataSource = obj.Getsolutioncode(True)
                ddlSwtSolC.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Private Sub BindSolution()
            Dim objsol As New BASS.BrinksArya.BusinessLogicLayer.solutioncode
            Try
                objsol.OrderBy = " Order by solution"
                ddlBASolC.DataSource = objsol.Getsolutioncode(True)
                ddlBASolC.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objsol.Dispose()
            End Try
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.BASwitchSolutionCode
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.BASwtSolutionCodeCollection

            obj.WhereClause = " where banetworksolutionid = " & Request.QueryString("id")
            itm = obj.GetSwtSolutionCodeInfo

            If Not ddlswitch.Items.FindByValue(itm(0).networkid) Is Nothing Then
                ddlswitch.Items.FindByValue(itm(0).networkid).Selected = True
            End If

            BindSwtSolution(itm(0).networkid)

            If Not ddlSwtSolC.Items.FindByValue(itm(0).networksolutionid) Is Nothing Then
                ddlSwtSolC.Items.FindByValue(itm(0).networksolutionid).Selected = True
            End If

            If Not ddlBASolC.Items.FindByValue(itm(0).basolutionid) Is Nothing Then
                ddlBASolC.Items.FindByValue(itm(0).basolutionid).Selected = True
            End If
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
            'If itm(0).iscorrected = "YES" Then
            '    rbcrtyes.Checked = True
            'Else
            '    rbcrtno.Checked = True
            'End If
           
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub



        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objsolutioncode As New BrinksArya.BusinessLogicLayer.BASwitchSolutionCode
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then

                    If objcommon.ValidateControl(Page.Validators) = True Then
                        Objsolutioncode.banetworksolutionid = Request.QueryString("id")
                        Objsolutioncode.networkid = ddlswitch.SelectedItem.Value
                        Objsolutioncode.networksolutionid = ddlSwtSolC.SelectedItem.Value
                        Objsolutioncode.basolutionid = ddlBASolC.SelectedItem.Value
                        Objsolutioncode.Remarks = txtremarks.Text
                        Objsolutioncode.AddedBy = Session("UserId")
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
                            Server.Transfer("BASwtSolutionCode.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('BASwtSolutionCode.aspx');")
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

        Private Sub ddlswitch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlswitch.SelectedIndexChanged
            BindSwtSolution(ddlswitch.SelectedItem.Value)
        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlBASolC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddlswitch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddlSwtSolC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        'End Sub 'OnLoad

    End Class

End Namespace
