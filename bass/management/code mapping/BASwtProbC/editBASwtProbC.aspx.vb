'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/20/2005
'Modified By    : VishalSingh
'Modified On    : 10/25/2005
'Path           : /masters/editproblemcode.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editproblemcode.aspx.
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

    Public Class editBASwtProbC
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer
        Protected WithEvents ddlswitch As System.Web.UI.WebControls.DropDownList
        ' Private TEXTAREA_ROWS As String


#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtproblemcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtproblem As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvproblem As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcallclass As System.Web.UI.WebControls.DropDownList
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvproblemcode As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvcallclass As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit BAIPL Switch Problem Integration"
            Try
                ddlcust.Focus()

                lbltitle.Text = "You are adding BA Switch Problem Code Information"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("BASwtProblemCode.aspx")
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        Me.ddlBAProbC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlSwtProbC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        txtmodifiedby.Text = Session("UserName")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding BA Switch Problem Code Information"
                                bindnetwork()
                                Call BindSwtSolution(-1)
                                Call BindBASolution()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying BA Switch Problem Code Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                bindnetwork()
                                Call BindBASolution()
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
        Public Sub bindnetwork()
            Try
                Dim Objnetwork As New BASS.BrinksArya.BusinessLogicLayer.Network
                Objnetwork.OrderBy = " Order by networkname"
                ddlcust.DataSource = Objnetwork.Getnetwork(True)
                ddlcust.DataBind()
                Objnetwork.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub BindSwtSolution(ByVal networkid As Integer)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.networkproblemcode
            Try
                obj.OrderBy = " Order by problem"
                obj.WhereClause = " where networkid = " & networkid
                ddlSwtProbC.DataSource = obj.GetNetworkProblemcode(True)
                ddlSwtProbC.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Private Sub BindBASolution()
            Dim objsol As New BASS.BrinksArya.BusinessLogicLayer.problemcode
            objsol.OrderBy = " Order by problem"
            Try
                ddlBAProbC.DataSource = objsol.Getproblemcode(True)
                ddlBAProbC.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objsol.Dispose()
            End Try
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.BASwtproblemcode
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.BASwtProblemCodeCollection
            Try
                obj.WhereClause = " where banetworkproblemid = " & Request.QueryString("id")
                itm = obj.GetSwtProblemCodeInfo

                If Not ddlcust.Items.FindByValue(itm(0).networkid) Is Nothing Then
                    ddlcust.Items.FindByValue(itm(0).networkid).Selected = True
                End If

                Call BindSwtSolution(itm(0).networkid)

                If Not ddlSwtProbC.Items.FindByValue(itm(0).networkproblemid) Is Nothing Then
                    ddlSwtProbC.Items.FindByValue(itm(0).networkproblemid).Selected = True
                End If

                If Not ddlBAProbC.Items.FindByValue(itm(0).baproblemid) Is Nothing Then
                    ddlBAProbC.Items.FindByValue(itm(0).baproblemid).Selected = True
                End If

                txtremarks.Text = itm(0).remarks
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
            Dim Objproblemcode As New BrinksArya.BusinessLogicLayer.BASwtproblemcode
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        Objproblemcode.banetworkproblemid = Request.QueryString("id")
                        'Objproblemcode.ProblemcodeId = Request.QueryString("id")
                        Objproblemcode.networkId = ddlcust.SelectedItem.Value
                        Objproblemcode.networkproblemid = ddlSwtProbC.SelectedItem.Value
                        Objproblemcode.baproblemid = ddlBAProbC.SelectedItem.Value
                        Objproblemcode.Remarks = txtremarks.Text
                        Objproblemcode.AddedBy = Session("UserId")
                        Objproblemcode.ModifiedBy = Session("UserId")
                        lblmessage.Text = ""
                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            dVal = Objproblemcode.Save()
                            If dVal >= 0 Then
                                lblmessage.Text = REC_ADDED
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            dVal = Objproblemcode.Edit()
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
                        Objproblemcode.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("BASwtProblemCode.aspx")
                        End If
                    End If
                End If
                Objproblemcode.Dispose()
                objcommon.Dispose()
            End Try

        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlBAProbC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddlSwtProbC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        'End Sub 'OnLoad
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('baswtproblemcode.aspx');")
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

        'Private Sub ddlswitch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlswitch.SelectedIndexChanged
        '    BindSwtSolution(ddlcust.SelectedItem.Value)
        'End Sub

        Private Sub ddlcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcust.SelectedIndexChanged
            BindSwtSolution(ddlcust.SelectedItem.Value)
        End Sub
    End Class

End Namespace
