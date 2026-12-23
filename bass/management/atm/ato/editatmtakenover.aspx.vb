Imports System
Imports System.Text


Namespace BASS

    Public Class editatmtakenover
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private ViewFlag As Boolean = True
        Private dval As Integer
        Protected WithEvents ibatmedit As ImageButton
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents lbSave As System.Web.UI.HtmlControls.HtmlInputButton


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            Dim retval As Integer
            Master.Page.Title = "Edit TakenOver Approval"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record

                    Me.ddlbranch.Focus()

                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    bindbank()
                    bindBranch()
                    Call bindatm(-1, -1)
                    bindatmreason()
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("atmtakenover.aspx")

                 
                    'Session("IsApproveAllowed") = (retval And 16) / 16
                    'Session("IsRejectAllowed") = (retval And 32) / 32

                    If retval > 0 Then
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlbank.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlatmnumber.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlatmreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        'If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                        '    lbreject.Visible = False
                        '    lbapprove.Visible = False
                        '    lbapex.Visible = False
                        'End If
                        If Session("IsApproveAllowed") = 0 Then
                            lbapprove.Visible = False
                            lbapex.Visible = False
                        End If
                        If Session("IsRejectAllowed") = 0 Then
                            lbreject.Visible = False
                        End If

                        If Editflg = 1 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding ATM Taken Over Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                lbreject.Visible = False
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(102, Session("GroupId")) 'HotKeylist Display
                                acatm.Attributes.Add("href", "javascript:view('ctl00_CPH2_ddlatmnumber');")
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 16) / 16 Then
                                lbltitle.Text = "You Are Approving ATM Taken Over Information"
                                lblmodifiedby.Text = "Approved By"
                                lblmodifiedon.Text = "Approved On"
                                'Call GetValues()'Binding all Dropdownlist in Form'
                                Call GetValuesForApprove() 'Form With Label values'
                                lbsubmit.Visible = False
                                lbsubmite.Visible = False
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(401, Session("GroupId")) 'HotKeylist Display
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        ElseIf Editflg = 3 Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are modifying ATM Taken Over Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                'Call GetValues()'Binding all Dropdownlist in Form'
                                Call GetValuesForApprove() 'Form With Label Values'
                                Call EnableValues()
                                lbreject.Visible = False
                                lbsubmit.Visible = True
                                lbsubmite.Visible = True
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(302, Session("GroupId")) 'HotKeylist Display
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        ViewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally


                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('atmtakenover.aspx');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmtakenover.aspx');")
            End If
        End Sub
        Private Sub EnableValues()
            ddlbank.Enabled = True
            ddlbranch.Enabled = True
            ddlatmnumber.Enabled = True
            ddlatmreason.Enabled = True
            txtstatusdate.Enabled = True
        End Sub
        Private Sub GetValues() 'Function with binding Dropdownlist'
            Dim obj As New BrinksArya.BusinessLogicLayer.atmTakenOver
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmTakenOverCollection
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            obj.WhereClause = " where atmdetailid = " & Request.QueryString("id")
            itm = obj.Get_atmTakenOver
            ddlbank.SelectedValue = itm(0).customerid

            ddlbranch.SelectedValue = itm(0).branchid
            bindatm(itm(0).customerid, itm(0).branchid)
            bindatmreason()
            If Not ddlatmnumber.Items.FindByValue(itm(0).atmid) Is Nothing Then
                ddlatmnumber.Items.FindByValue(itm(0).atmid).Selected = True
                acatmedit.Attributes.Add("onclick", "GetUrl('../../atm/atm/editatm.aspx?flg=5&atmid=" & itm(0).atmid & "&amp;su=')")
            End If

            If Not ddlatmreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                ddlatmreason.Items.FindByValue(itm(0).reasonid).Selected = True
            End If

            txtstatusdate.Text = objcommon.getBritishFormatDate(itm(0).takenoverdate)
            txtremarks.Text = itm(0).remarks
            ddlbank.Enabled = False
            ddlbranch.Enabled = False
            ddlatmnumber.Enabled = False
            ddlatmreason.Enabled = False
            txtstatusdate.Enabled = False
            obj.Dispose()
            objcommon.Dispose()
            itm = Nothing
        End Sub

        Private Sub GetValuesForApprove() 'without binding dropdownlist Function' 
            Dim obj As New BrinksArya.BusinessLogicLayer.atmTakenOver
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmTakenOverCollection
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            obj.WhereClause = " where atmdetailid = " & Request.QueryString("id")
            itm = obj.Get_atmTakenOver
            lblcustname.Text = itm(0).customername
            lblbranch.Text = itm(0).branchname
            lblatm.Text = itm(0).atmnumber
            Me.lblatmreason.Text = itm(0).reason
            Me.lblatmno.Text = itm(0).atmid
            Me.lblreasonid.Text = itm(0).reasonid
            lbltodate.Text = objcommon.getBritishFormatDate(itm(0).takenoverdate)
            acatm.Attributes.Add("href", "javascript:viewLbl(" & lblatmno.Text & ");")
            acatmedit.Attributes.Add("onclick", "GetUrl('../../atm/atm/editatm.aspx?flg=5&atmid=" & itm(0).atmid & "&amp;su=')")
            txtstatusdate.Text = objcommon.getBritishFormatDate(itm(0).takenoverdate)
            txtremarks.Text = itm(0).remarks
            Getdisable()
            obj.Dispose()
            objcommon.Dispose()
            itm = Nothing
        End Sub
        Sub Getdisable() 'This Function is for disable all the dropdownlist '
            ddlbank.Visible = False
            ddlbranch.Visible = False
            ddlatmnumber.Visible = False
            ddlatmreason.Visible = False
            txtstatusdate.Visible = False
            Rangeddlbank.Enabled = False
            rangeddlbranch.Enabled = False
            rfvddlatmnumber.Enabled = False
            Rangeddlatmnumber.Enabled = False
            rgtxtstatusdate.Enabled = False
            rangeatmreason.Enabled = False
            Requiredfieldvalidator26.Enabled = False
            txtstatusdate.Enabled = False

        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approveid As Integer)
            Dim ObjAtmtakenover As New BrinksArya.BusinessLogicLayer.atmTakenOver
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    ObjAtmtakenover.atmid = Me.ddlatmnumber.SelectedValue.ToString
                    ObjAtmtakenover.takenOverDate = objcommon.GetUSFormatDate(txtstatusdate.Text)
                    ObjAtmtakenover.reasonid = Me.ddlatmreason.SelectedValue.ToString
                    ObjAtmtakenover.remarks = txtremarks.Text
                    ObjAtmtakenover.AddedBy = Session("UserId")
                    ObjAtmtakenover.ModifiedBy = Session("UserId")
                    ObjAtmtakenover.atmdetailid = Request.QueryString("id")
                    ObjAtmtakenover.statusid = ConfigurationManager.AppSettings("TakenOver")
                    ObjAtmtakenover.approvedbyid = Session("UserId")
                    ObjAtmtakenover.isrejected = 0
                    lblmessage.Text = ""
                    ObjAtmtakenover.isapproved = approveid

                    If Request.QueryString("flg") = 1 Then
                        dval = ObjAtmtakenover.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            objcommon.UpdateAtmForXml()

                            If approveid <> 1 Then

                                lbreject.Disabled = True
                                lbapex.Disabled = True
                                lbapprove.Disabled = True
                            End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        ObjAtmtakenover.atmdetailid = Request.QueryString("id")
                        dval = ObjAtmtakenover.ApproveATM()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            objcommon.UpdateAtmForXml()

                            lbreject.Disabled = True
                            lbapex.Disabled = True
                            lbapprove.Disabled = True
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 3 Then
                        ObjAtmtakenover.atmdetailid = Request.QueryString("id") '*****'
                        ObjAtmtakenover.atmid = Me.lblatmno.Text  '*****'                 'This code is for reteieving values from Label not from Dropdownlist '
                        ObjAtmtakenover.takenOverDate = objcommon.GetUSFormatDate(Me.lbltodate.Text) '****' 
                        ObjAtmtakenover.reasonid = lblreasonid.Text '****'
                        ObjAtmtakenover.remarks = txtremarks.Text '****'

                        dval = ObjAtmtakenover.Edit
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            objcommon.UpdateAtmForXml()

                            If approveid <> 1 Then

                            End If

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
                    Dim obj1 As New BrinksArya.BusinessLogicLayer.Common
                    obj1.UpdateXml()
                    obj1.Dispose()
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer("atmtakenover.aspx")
                        Else
                            Server.Transfer("atmtakenover.aspx")
                        End If
                    End If
                End If
                ObjAtmtakenover.Dispose()
                objcommon.Dispose()
            End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -1
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -1
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Public Sub bindbank()
            Dim Objbank As New BASS.BrinksArya.BusinessLogicLayer.Customer

            ddlbank.DataSource = Objbank.GetCustomer(True)
            ddlbank.DataBind()

            Objbank.Dispose()

        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch

            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()

            Objbranch.Dispose()

        End Sub
        Private Sub bindatm(ByVal customerid As Integer, ByVal branchid As Integer)
            ddlatmnumber.ClearSelection()
            Dim strQuery As New StringBuilder
            Dim Objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try

                If ddlbank.SelectedItem.Value.ToString <> "" And ddlbranch.SelectedItem.Value.ToString <> "" Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & customerid & " and branchid=" & branchid & " and statusid=3 ") Else strQuery.Append(" and customerid =" & customerid & " and branchid=" & branchid & " and statusid=3 ")
                End If

                Objatm.WhereClause = strQuery.ToString
                ddlatmnumber.DataSource = Objatm.GetAtm(True)
                ddlatmnumber.DataBind()

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objatm.Dispose()
                ObjCommon.Dispose()
                strQuery = Nothing
            End Try
        End Sub
        Private Sub bindatmreason()
            ddlatmreason.ClearSelection()
            Dim strQuery As New StringBuilder
            Dim Objatmreason As New BASS.BrinksArya.BusinessLogicLayer.atmReason
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            ddlatmreason.DataSource = Objatmreason.Get_atmReason(True)
            ddlatmreason.DataBind()

            Objatmreason.Dispose()
            ObjCommon.Dispose()
            strQuery = Nothing

        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindatm(ddlbank.SelectedItem.Value, ddlbranch.SelectedItem.Value)
            bindatmreason()
        End Sub

        Private Sub lbapex_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapex.ServerClick
            SubmitValue(True, 1)
        End Sub

        Private Sub lbapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprove.ServerClick
            SubmitValue(False, 1)
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, 0)
            lbapprove.Visible = False
            lbapex.Visible = False
        End Sub

        Private Sub lbsubmite_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmite.ServerClick
            SubmitValue(True, 0)
            lbapprove.Visible = False
            lbapex.Visible = False
        End Sub
    End Class

End Namespace
