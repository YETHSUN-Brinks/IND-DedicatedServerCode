'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/20/2005
'Modified By    : Tejaswini
'Modified On    : 10/25/2005
'Path           : /masters/editcustproblemcode.aspx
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

    Public Class editCustProbC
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
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit Customer Problem Description"
            Try
                txtproblemcode.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("CustProblemCode.aspx")



                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        Me.ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Customer Problem Code Information"
                                bindnetwork()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Customer Problem Code Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                bindnetwork()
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

            Dim Objnetwork As New BASS.BrinksArya.BusinessLogicLayer.Customer
            Objnetwork.OrderBy = " Order by customername"
            ddlcust.DataSource = Objnetwork.GetCustomer(True)
            ddlcust.DataBind()
            Objnetwork.Dispose()
           
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.customerproblemcode
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CustomerProblemcodeCollection

            obj.WhereClause = " where customerproblemid = " & Request.QueryString("id")

            itm = obj.GetCustomerProblemcode

            If Not ddlcust.Items.FindByValue(itm(0).customerid) Is Nothing Then
                ddlcust.Items.FindByValue(itm(0).customerid).Selected = True
            End If

            txtproblemcode.Text = itm(0).problemcode
            txtproblem.Text = itm(0).problem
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
            Dim Objproblemcode As New BrinksArya.BusinessLogicLayer.customerproblemcode
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        Objproblemcode.customerproblemid = Request.QueryString("id")
                        Objproblemcode.Problemcode = txtproblemcode.Text
                        Objproblemcode.Problem = txtproblem.Text
                        Objproblemcode.Remarks = txtremarks.Text
                        Objproblemcode.AddedBy = Session("UserId")
                        Objproblemcode.ModifiedBy = Session("UserId")
                        Objproblemcode.customerid = ddlcust.SelectedItem.Value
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
                            Server.Transfer("custproblemcode.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('custproblemcode.aspx');")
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
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        'End Sub 'OnLoad

    End Class

End Namespace
