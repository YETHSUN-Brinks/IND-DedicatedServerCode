'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/20/2005
'Modified By    : Tejaswini
'Modified On    : 12/23/2005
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

    Public Class editBACustProbC
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer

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
            Master.Page.Title = "Edit BAIPL Customer Problem Integration"
            Try
                ddlcust.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("BACustProblemCode.aspx")


                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        Me.ddlBAProbC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlSwtProbC.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        txtmodifiedby.Text = Session("UserName")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding BA Customer Problem Code Information"
                                Call BindCustomer()
                                Call BindSwtSolution(-1)
                                Call BindBASolution()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying BA Customer Problem Code Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                Call BindCustomer()
                                Call BindSwtSolution(-1)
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
        Private Sub BindCustomer()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Customer
            obj.OrderBy = " Order by customername"
            ddlcust.DataSource = obj.GetCustomer(True)
            ddlcust.DataBind()
            
        End Sub
        Private Sub BindSwtSolution(ByVal customerid As Integer)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.customerproblemcode
            Try
                obj.OrderBy = " Order by problem"
                obj.WhereClause = " where customerid = " & customerid
                ddlSwtProbC.DataSource = obj.GetCustomerProblemcode(True)
                ddlSwtProbC.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Private Sub BindBASolution()
            Dim objsol As New BASS.BrinksArya.BusinessLogicLayer.problemcode
            Try
                objsol.OrderBy = " Order by problem"
                ddlBAProbC.DataSource = objsol.Getproblemcode(True)
                ddlBAProbC.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objsol.Dispose()
            End Try
        End Sub


        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.BAcustomerproblemcode
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.BACustomerProblemCodeCollection
            Try
                obj.WhereClause = " where bacustomerproblemid = " & Request.QueryString("id")
                itm = obj.GetCustomerProblemCodeInfo
                If Not ddlcust.Items.FindByValue(itm(0).customerid) Is Nothing Then
                    ddlcust.Items.FindByValue(itm(0).customerid).Selected = True
                End If

                Call BindSwtSolution(itm(0).customerid)

                If Not ddlSwtProbC.Items.FindByValue(itm(0).customerproblemid) Is Nothing Then
                    ddlSwtProbC.Items.FindByValue(itm(0).customerproblemid).Selected = True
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
            Dim Objproblemcode As New BrinksArya.BusinessLogicLayer.BAcustomerproblemcode
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        Objproblemcode.bacustomerproblemid = Request.QueryString("id")
                        Objproblemcode.customerid = ddlcust.SelectedItem.Value
                        Objproblemcode.customerproblemid = ddlSwtProbC.SelectedItem.Value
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
                objcommon.Dispose()
                Objproblemcode.Dispose()
                If dVal >= 0 Then
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("BACustProblemCode.aspx")
                        End If
                    End If
                End If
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
                btnclose.Attributes.Add("onclick", "cancelme('BACustProblemCode.aspx');")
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
        Private Sub ddlcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcust.SelectedIndexChanged
            Try
                Call BindSwtSolution(ddlcust.SelectedItem.Value)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
    End Class

End Namespace
