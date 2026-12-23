
Namespace BASS
    Partial Class editspokelocation
        Inherits System.Web.UI.Page
        Dim dval As Integer
        Private viewFlag As Boolean = True


        Private Image As String
        Private Editflg As String
        Private Image_Name As String = Nothing


        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetVal As Integer
            Master.Page.Title = " Spoke Location"
            Try
                ddlbranch.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    'Me.lbsubmit.Attributes.Add("onclick", "return ValidationCheck();")
                    'Me.lbSave.Attributes.Add("onclick", "return ValidationCheck();")
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("spokelocation.aspx")

                    If RetVal > 0 Then

                        bindbranch()
                        ddlbranch.ClearSelection()
                        'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        End If
                        If Request.QueryString("flg") = 3 Then
                            str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                            str1 = str.Substring(3)
                        End If
                        RegisterCloseScript()
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Spoke Location Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME

                                'Mdifying existing record
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = "2" Then
                            bindbranch()
                            ddlbranch.ClearSelection()
                            ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If

                            lbltitle.Text = "You are modifying Spoke Location Information"
                            txtmodifiedby.Text = Session("UserName")
                            txtmodifiedon.Text = CREATED_DATETIME

                            Call GetValues()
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
                btnclose.Attributes.Add("onclick", "cancelme('spokelocation.aspx');")
            End If
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.SpokeLocation
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.SpokeLocationCollection
            obj.WhereClause = " where spokelocationid = " & Request.QueryString("id")
            itm = obj.GetSpokelocation()
            ddlbranch.SelectedValue = itm(0).branchid
            txtSpokeLoc.Text = itm(0).spokelocation
            obj.Dispose()
            itm = Nothing

        End Sub


        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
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
        Sub SubmitValue(ByVal VReturn As Boolean)
            Try
                If Page.IsValid = True Then
                    Dim ObjR As New BrinksArya.BusinessLogicLayer.SpokeLocation
                    ObjR.spokelocationid = Request.QueryString("id")
                    ObjR.branchid = ddlbranch.SelectedItem.Value.ToString
                    ObjR.spokelocation = txtSpokeLoc.Text
                    ObjR.AddedBy = Convert.ToInt32(Session("UserID"))
                    ObjR.ModifiedBy = Convert.ToInt32(Session("UserID"))
                    If Request.QueryString("flg") = 1 Then
                        dval = ObjR.Save
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If

                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjR.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If vflage Then Server.Transfer("device.aspx")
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
                        Server.Transfer("spokelocation.aspx")
                    End If
                End If
            End Try
        End Sub

        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e)
            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub

     
    End Class
End Namespace

