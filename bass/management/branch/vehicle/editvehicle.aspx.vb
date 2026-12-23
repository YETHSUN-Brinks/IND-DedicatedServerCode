Namespace BASS

    Public Class editvehicle
        Inherits System.Web.UI.Page


#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtpurchesdate As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtregistrationdate As System.Web.UI.WebControls.TextBox
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dval As Integer

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit Vehicle Details"
            Try
                ddlbranch.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    Call bindbranch()
                    ddlbranch.ClearSelection()
                    'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                        ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    End If
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("vehicle.aspx")


                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Branch Employees Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Branch Employees Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call GetValues()
                                viewFlag = True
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

                If (viewFlag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = "3" Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('vehicle.aspx');")
            End If
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objvehicle As New BrinksArya.BusinessLogicLayer.Vehicle
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            If Page.IsValid = True Then
                Try
                    If Page.IsValid = True Then
                        '' Changes Made By Santosh R Dube ON 25-11-2008 (START)
                        'Objvehicle.branchvehicleid = Request.QueryString("id")
                        '' Changes Made By Santosh R Dube ON 25-11-2008 (START)
                        Objvehicle.branchid = ddlbranch.SelectedValue.ToString
                        Objvehicle.vehicleno = txtvehicleno.Text.ToString
                        Objvehicle.remarks = txtremarks.Text
                        Objvehicle.AddedBy = Session("UserId")
                        Objvehicle.ModifiedBy = Session("UserId")
                        lblmessage.Text = ""
                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            dval = Objvehicle.Save()
                            If dval >= 0 Then
                                lblmessage.Text = REC_ADDED

                            ElseIf dval = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            dval = Objvehicle.Edit()
                            If dval >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                                'If VReturn = True Then
                                '    Server.Transfer("vehicle.aspx")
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
                            Objvehicle.Dispose()
                            objcommon.Dispose()
                            If Request.QueryString("flg") = 3 Then
                                Server.Transfer(str1)
                            Else
                                Server.Transfer("vehicle.aspx")
                            End If
                        End If
                    End If
                End Try
            End If
        End Sub

        Sub bindbranch()
            Try
                Dim objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
                objbranch.WhereClause = session("BRANCH_IDS")
                ddlbranch.DataSource = objbranch.Getbranch(True)
                ddlbranch.DataBind()
                objbranch.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub GetValues()
            Dim objvehicle As New BrinksArya.BusinessLogicLayer.Vehicle
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.VehicleCollection
            Try
                objvehicle.WhereClause = " where branchvehicleid = " & Request.QueryString("id")
                itm = objvehicle.Getvehicle
                ddlbranch.SelectedValue = itm(0).branchid
                txtvehicleno.Text = itm(0).vehicleno
                txtremarks.Text = itm(0).remarks
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objvehicle.Dispose()
                itm = Nothing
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

        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e)
        '    ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub
    End Class

End Namespace
