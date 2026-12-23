Namespace BASS

    Public Class editatmlandmark
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Public dval As Integer
#Region " Web Form Designer Generated Code "
        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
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
                    Master.Page.Title = "Edit Atm Landmark"
                    Me.txtatmlandmark.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("atmLandmark.aspx")
                   
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then

                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlloc.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ' Adding new record
                        txtmodifiedby.Text = Session("UserName")
                        bindbranch()
                        ddlbranch.ClearSelection()
                        If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        End If
                        'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        bindlocation(Session("branchid"))
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You Are adding ATM Landmark Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You Are modifying ATM Landmark Information"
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

                If (viewFlag = False) Then Server.Transfer("../../../blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmLandmark.aspx');")
            End If
        End Sub
        Sub bindlocation(ByVal branchid As Integer)
            Dim Objlocation As New BrinksArya.BusinessLogicLayer.atmLocation
            Objlocation.OrderBy = " Order by locationname"
            Objlocation.WhereClause = " Where branchid=" & branchid
            ddlloc.DataSource = Objlocation.Get_atmLocation(True)
            ddlloc.DataBind()
            Objlocation.Dispose()
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindlocation(ddlbranch.SelectedItem.Value)
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.atmLandmark
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmLandmarkCollection
            Try
                obj.WhereClause = " where landmarkid = " & Request.QueryString("id")
                itm = obj.Get_atmLandmark
                txtatmlandmark.Text = itm(0).atmlandmarkname
                ddlbranch.ClearSelection()
                If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
                bindlocation(itm(0).branchid)
                If Not ddlloc.Items.FindByValue(itm(0).locationid) Is Nothing Then
                    ddlloc.Items.FindByValue(itm(0).locationid).Selected = True
                End If

                
                txtremarks.Text = itm(0).remarks
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjAtmlandmark As New BrinksArya.BusinessLogicLayer.atmLandmark
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    ObjAtmlandmark.atmLandmarkid = Request.QueryString("id")
                    ObjAtmlandmark.atmLandmarkname = txtatmlandmark.Text
                    If ddlbranch.SelectedValue.ToString <> 0 Then ObjAtmlandmark.branchid = ddlbranch.SelectedValue.ToString
                    ObjAtmlandmark.locationid = ddlloc.SelectedItem.Value
                    ObjAtmlandmark.remarks = txtremarks.Text
                    ObjAtmlandmark.AddedBy = Session("UserId")
                    ObjAtmlandmark.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjAtmlandmark.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjAtmlandmark.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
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
                    ObjAtmlandmark.Dispose()
                    objcommon.Dispose()
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmlandmark.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
            
        End Sub


    End Class

End Namespace
