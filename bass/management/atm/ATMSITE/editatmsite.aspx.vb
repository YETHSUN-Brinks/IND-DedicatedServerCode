Namespace BASS

    Public Class editatmsite
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflg As Boolean = True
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
            Dim retVal As Integer
            Master.Page.Title = "Edit Atm Site"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then

                    Me.txtatmsitecode.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    retVal = BassMst.GetPermission("atmsite.aspx")

                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    
                    If retVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = Now()
                        If Editflg = 1 Or Editflg = 3 Then
                            If (retVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Atm Site Information"
                                BindBranch()
                                ddlbranch.ClearSelection()
                                If Not ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                viewflg = True
                                Binndlocation(ddlbranch.SelectedItem.Value)
                                BindLandmark(ddlbranch.SelectedItem.Value, ddllocation.SelectedItem.Value)
                            Else
                                viewflg = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = 2 Then
                            If (retVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Atm Site Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                BindBranch()
                                Call GetValues()
                                viewflg = True
                            Else
                                viewflg = False
                            End If
                        End If
                    Else
                        viewflg = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If (viewflg = False) Then Server.Transfer("../../../blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmsite.aspx');")
            End If
        End Sub
       
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.atmsite
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.atmsiteCollection
            obj.WhereClause = " where atmsiteid = " & Request.QueryString("id")
            itm = obj.Getatmsite
            txtatmsitecode.Text = itm(0).atmsitecode
            txtatmsitename.Text = itm(0).atmsite
            txtremarks.Text = itm(0).remarks
            ddlbranch.ClearSelection()
            ddlland.ClearSelection()

            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If
            Binndlocation(ddlbranch.SelectedItem.Value)
            If Not ddllocation.Items.FindByValue(itm(0).locationid) Is Nothing Then
                ddllocation.Items.FindByValue(itm(0).locationid).Selected = True
            End If
            BindLandmark(ddlbranch.SelectedValue, ddllocation.SelectedItem.Value)
            If Not ddlland.Items.FindByValue(itm(0).landmarkid) Is Nothing Then
                ddlland.Items.FindByValue(itm(0).landmarkid).Selected = True
            End If
            ddlbranch.Enabled = False
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            If Page.IsValid = True Then
                Dim Objatmsite As New BrinksArya.BusinessLogicLayer.atmsite
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    Objatmsite.atmsiteid = Request.QueryString("id")
                    Objatmsite.landmarkid = ddlland.SelectedItem.Value
                    Objatmsite.locationid = ddllocation.SelectedItem.Value
                    Objatmsite.atmsiteCode = Me.txtatmsitecode.Text
                    Objatmsite.atmsite = Me.txtatmsitename.Text
                    Objatmsite.remarks = txtremarks.Text
                    Objatmsite.AddedBy = Session("UserId")
                    Objatmsite.ModifiedBy = Session("UserId")

                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = Objatmsite.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                            objcommon.UpdateAtmSiteForXml()
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Objatmsite.Edit()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            objcommon.UpdateAtmSiteForXml()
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
                            Objatmsite.Dispose()
                            objcommon.Dispose()
                            If Request.QueryString("flg") = 3 Then
                                Server.Transfer(str1)
                            Else
                                Server.Transfer("atmsite.aspx")
                            End If
                        End If
                    End If
                End Try
            End If
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Sub BindLandmark(ByVal branchid As Integer, ByVal locationid As Integer)
            Dim objland As New BASS.BrinksArya.BusinessLogicLayer.atmLandmark
            objland.OrderBy = " Order by landmarkname"
            objland.WhereClause = " where branchid = " & branchid & " and locationid = " & locationid
            ddlland.DataSource = objland.Get_atmLandmark(True)
            ddlland.DataBind()
            objland.Dispose()
        End Sub
        Sub BindBranch()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            obj.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()
        End Sub

        Private Sub Binndlocation(ByVal branchid As Integer)
            Dim objlocation As New BASS.BrinksArya.BusinessLogicLayer.atmLocation
            objlocation.OrderBy = " Order by locationname"
            objlocation.WhereClause = " where branchid = " & branchid
            ddllocation.DataSource = objlocation.Get_atmLocation(True)
            ddllocation.DataBind()
            objlocation.Dispose()
        End Sub
        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Binndlocation(ddlbranch.SelectedItem.Value)
            BindLandmark(ddlbranch.SelectedItem.Value, ddllocation.SelectedItem.Value)
        End Sub
        Protected Sub ddllocation_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddllocation.SelectedIndexChanged
            BindLandmark(ddlbranch.SelectedItem.Value, ddllocation.SelectedItem.Value)
        End Sub
    End Class
    
End Namespace
