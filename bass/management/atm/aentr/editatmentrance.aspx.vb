Namespace BASS
    Public Class editatmEntrance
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
            Dim RetVal As Integer

            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Master.Page.Title = " Edit Atm Entrance"
                    txtatmEntrance.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("atmentrance.aspx")
                    

                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You Are adding ATM Entrance Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You Are modifying ATM Entrance Information"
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

                If (viewflag = False) Then Server.Transfer("../../../blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            Try
                If Request.QueryString("flg") = 3 Then
                    btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
                Else
                    btnclose.Attributes.Add("onclick", "cancelme('atmentrance.aspx');")
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.atmEntrance
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmEntranceCollection
            Try
                obj.WhereClause = " where atmEntranceid = " & Request.QueryString("id")
                itm = obj.Get_atmEntranceData
                txtatmEntrance.Text = itm(0).atmEntrance
                txtremarks.Text = itm(0).remarks
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjAtmEntrance As New BrinksArya.BusinessLogicLayer.atmEntrance
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                ObjAtmEntrance.atmEntranceid = Request.QueryString("id")
                ObjAtmEntrance.atmEntrance = txtatmEntrance.Text.ToString
                ObjAtmEntrance.remarks = txtremarks.Text
                ObjAtmEntrance.AddedBy = Session("UserId")
                ObjAtmEntrance.ModifiedBy = Session("UserId")
                lblmessage.Text = ""
                If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                    dVal = ObjAtmEntrance.Save()
                    If dVal >= 0 Then
                        lblmessage.Text = REC_ADDED
                    ElseIf dVal = -1 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If
                ElseIf Request.QueryString("flg") = 2 Then
                    dVal = ObjAtmEntrance.Edit()
                    If dVal >= 0 Then
                        lblmessage.Text = REC_MODIDIED
                    ElseIf dVal = -1 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmEntrance.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
