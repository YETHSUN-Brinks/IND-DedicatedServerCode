Imports System
Imports System.Data
Imports System.Text
Imports System.Web.UI
Imports BASS

Namespace BASS
    Public Class editatmtransfer
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub



        Protected WithEvents txtAdded As System.Web.UI.WebControls.TextBox
        Protected WithEvents imgatm As System.Web.UI.HtmlControls.HtmlImage

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim retval As Integer

            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Edit Transfer History"

                    ddlbranchfrom.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("atmtransfer.aspx")


                    ' Session("IsApproveAllowed") = (retval And 16) / 16
                    'Session("IsRejectAllowed") = (retval And 32) / 32

                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If retval > 0 Then
                        '  Me.txttrfdate.Attributes.Add("OnBlur", DATE_CHECK + "('txttrfdate','Transfer');")
                        Me.txttrfdate.Attributes.Add("OnKeyPress", DATE_NUMBER)
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        Me.ddlbranchfrom.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlbranchto.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlatm.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        txtAddedby.Text = Session("UserName")
                        txtAddedon.Text = Now()
                        Call bindbranch(ddlbranchfrom)
                        ddlbranchfrom.ClearSelection()

                        If Not Me.ddlbranchfrom.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranchfrom.Items.FindByValue(Session("branchid")).Selected = True
                        End If

                        Call bindbranch(ddlbranchto)
                        ddlbranchto.ClearSelection()

                        If Not Me.ddlbranchto.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranchto.Items.FindByValue(Session("branchid")).Selected = True
                        End If


                        Call bindcustomername(Session("branchid"))
                        Call bindatm(-1, -1)
                        Call bindatmreason()
                        'If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                        '    'lbreject.Visible = False
                        '    getVisible()
                        'End If
                        If Session("IsApproveAllowed") = 0 Then
                            lbappex.Visible = False
                            lbapprove.Visible = False
                        End If
                        If Session("IsRejectAllowed") = 0 Then lbreject.Visible = False
                        If Editflg = 1 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding ATM Transfer Information"
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(202, Session("GroupId"))
                                viewflag = True
                                acatm.Attributes.Add("href", "javascript:view('ctl00_CPH2_ddlatm');")
                                'lbreject.Visible = False
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are Approving ATM Transfer Information"
                                lblmodifiedby.Text = "Approve By"
                                lblmodifiedon.Text = "Approve On"
                                Me.lbreject.Visible = True
                                'Call GetValues()'This function Binds all dropDownlist'
                                Call GetValuesForApprove() 'This Function Binds only Label'
                                Call getApproveVisible()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 3 Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are Modifing ATM Transfer Information"
                                lblmodifiedby.Text = "Modifie By"
                                lblmodifiedon.Text = "Modifie On"
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(202, Session("GroupId"))
                                'Call GetValues()'This function Binds all dropDownlist'
                                Call GetValuesForApprove() 'This Function Binds only Label'
                                Call getApproveVisible()
                                ddlreason.Visible = True
                                lblatmreason.Visible = False
                                rangeddlreason.Enabled = True

                                Me.lbappex.Attributes.Add("OnClick", DATE_CHECK + "('txttrfdate','Transfer');")
                                Me.lbsubmit.Attributes.Add("OnClick", DATE_CHECK & "('txttrfdate','Transfer');")
                                Me.lbsubex.Attributes.Add("OnClick", DATE_CHECK & "('txttrfdate','Transfer');")
                                Me.lbapprove.Attributes.Add("OnClick", DATE_CHECK & "('txttrfdate','Transfer');")
                                'lbreject.Visible = False
                                ' Me.ddlatm.Enabled = False
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If (viewflag = False) Then Server.Transfer("../../../blankpage.aspx")
            End Try
        End Sub
        Sub bindbranch(ByVal objddlbranch As DropDownList)
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            objddlbranch.DataSource = Objbranch.Getbranch(True)
            objddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub bindcustomername(ByVal branchid As Integer)
            Dim Objcustomername As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objcustomername.OrderBy = " Order by customername"
            Objcustomername.WhereClause = " where branchid=" & branchid
            ddlcustomer.DataSource = Objcustomername.GetBranchCustomer(True)
            ddlcustomer.DataBind()
            Objcustomername.Dispose()
        End Sub
        Private Sub bindatm(ByVal BranchId As Integer, ByVal CustomerId As Integer)
            ddlatm.ClearSelection()
            Dim Objatm As New BASS.BrinksArya.BusinessLogicLayer.AtmTransfer
            Objatm.OrderBy = " Order by atmnumber"
            Dim Query As String = "where branchid= " & BranchId & " and customerid=" & CustomerId
            If Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 3 Then
                Objatm.WhereClause = Query
                ddlatm.DataSource = Objatm.GetEditAtmTransfer
            Else
                Objatm.WhereClause = Query
                ddlatm.DataSource = Objatm.GetTransferAtm
            End If
            ddlatm.DataBind()
            Objatm.Dispose()
        End Sub
        Private Sub bindatmreason()
            ddlreason.ClearSelection()
            Dim strQuery As New StringBuilder
            Dim Objatmreason As New BASS.BrinksArya.BusinessLogicLayer.atmReason
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objatmreason.OrderBy = " Order by reason"
            Objatmreason.WhereClause = strQuery.ToString
            ddlreason.DataSource = Objatmreason.Get_atmReason(True)
            ddlreason.DataBind()
            Objatmreason.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmtransfer.aspx');")
            End If
        End Sub
        Private Sub getVisible()
            lbappex.Visible = False
            lbapprove.Visible = False
            'lbreject.Visible = False
        End Sub
        Private Sub getApproveVisible()
            imgbranchfrom.Visible = False
            imgbranchto.Visible = False
            imgcustomer.Visible = False
            'imgatm.Visible = False
            imgreason.Visible = False
            ddlbranchfrom.Visible = False
            ddlbranchto.Visible = False
            ddlcustomer.Visible = False
            ddlatm.Visible = False
            ddlreason.Visible = False
            txtnewatmcode.Visible = False
            txttrfdate.Visible = False
            'lbreject.Visible = True
            lbsubmit.Visible = False
            lbsubex.Visible = False

            lbappex.Attributes.Add("accessKey", "e")
            lblhotkey.Text = GlobelFunction.HotkeylistAll(203, Session("GroupId"))
        End Sub
        Private Sub GetValues()
            Dim com As New BrinksArya.BusinessLogicLayer.Common
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmTransfer
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmTransferCollection


            obj.WhereClause = " where atmtransferid = " & Request.QueryString("id")
            itm = obj.Get_AtmTransfer

            If Not ddlcustomer.Items.FindByValue(itm(0).customerid) Is Nothing Then
                ddlcustomer.ClearSelection()
                ddlcustomer.Items.FindByValue(itm(0).customerid).Selected = True
                'ddlcustomer.SelectedValue = itm(0).customerid
            End If

            If Not ddlbranchfrom.Items.FindByValue(itm(0).cashbranchid) Is Nothing Then
                ddlbranchfrom.ClearSelection()
                ddlbranchfrom.Items.FindByValue(itm(0).cashbranchid).Selected = True
                'ddlbranch.SelectedValue = itm(0).branchid
            End If
            If Not ddlbranchto.Items.FindByValue(itm(0).tobranchid) Is Nothing Then
                ddlbranchto.ClearSelection()
                ddlbranchto.Items.FindByValue(itm(0).tobranchid).Selected = True
                'ddlbranch.SelectedValue = itm(0).branchid
            End If

            bindatm(itm(0).cashbranchid, itm(0).customerid)
            If Not ddlatm.Items.FindByValue(itm(0).oldatmid) Is Nothing Then
                ddlatm.ClearSelection()
                ddlatm.Items.FindByValue(itm(0).oldatmid).Selected = True

                'ddlatm.SelectedValue = itm(0).atmid
            End If
            bindatmreason()
            If Not ddlreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                ddlreason.ClearSelection()
                ddlreason.Items.FindByValue(itm(0).reasonid).Selected = True
            End If
            txtnewatmcode.Text = itm(0).newatmnumber
            txttrfdate.Text = com.getBritishFormatDate(itm(0).transferdate)
            txtremarks.Text = itm(0).remarks

            
            obj.Dispose()
            itm = Nothing
            com.Dispose()

        End Sub
        Private Sub GetValuesForApprove() 'This function binds only label not dropdownlist'
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmTransfer
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmTransferCollection

            Try
                obj.WhereClause = " where atmtransferid = " & Request.QueryString("id")
                itm = obj.Get_AtmTransfer
                lblcustname.Text = itm(0).customername
                lblbranch.Text = itm(0).frombranchname
                lbltobranch.Text = itm(0).tobranchname
                lblatm.Text = itm(0).oldatmnumber
                lblbranchidto.Text = itm(0).tobranchid
                lblbranchidfrom.Text = itm(0).cashbranchid
                'lblnewatm.Text = itm(0)
                lblnewatmnumber.Text = itm(0).newatmnumber
                Me.lblatmreason.Text = itm(0).reason
                Me.lblatmno.Text = itm(0).oldatmid
                Me.lblreasonid.Text = itm(0).reasonid
                acatm.Attributes.Add("href", "javascript:viewLbl(" & lblatmno.Text & ");")
                lbltodate.Text = objcommon.getBritishFormatDate(itm(0).transferdate)

                Call GetDisable()
                Call bindatmreason()
                bindatmreason()
                If Not ddlreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                    ddlreason.ClearSelection()
                    ddlreason.Items.FindByValue(itm(0).reasonid).Selected = True
                End If
                txtnewatmcode.Text = itm(0).newatmnumber
                txttrfdate.Text = objcommon.getBritishFormatDate(itm(0).transferdate)
                txtremarks.Text = itm(0).remarks


            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Sub
        Sub GetDisable()
            ddlbranchfrom.Visible = False
            ddlbranchto.Visible = False
            ddlcustomer.Visible = False
            ddlatm.Visible = False
            ddlreason.Visible = False
            rangeddlreason.Enabled = False
            Rangeddlbranchfrom.Enabled = False
            Rangeddlbranchto.Enabled = False
            rangeddlcust.Enabled = False
            Rangeddlatm.Enabled = False
            Requirednewatmcode.Enabled = False
            Requiredtxttrfdate.Enabled = False
            imgbranchfrom.Visible = False
            imgbranchto.Visible = False
            imgcustomer.Visible = False
            'txtnewatmcode.Visible = False
            'lbltodate.Visible = False
        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -1
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -1
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub ddlbranchfrom_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranchfrom.SelectedIndexChanged
            bindcustomername(ddlbranchfrom.SelectedItem.Value)
            'bindatm(-1, -1)
        End Sub

        Private Sub ddlcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcustomer.SelectedIndexChanged
            bindatm(ddlbranchfrom.SelectedItem.Value, ddlcustomer.SelectedItem.Value)
        End Sub

        Private Sub ddlatm_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatm.SelectedIndexChanged
            txtnewatmcode.Text = ddlatm.SelectedItem.Text
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, 0)
            getVisible()
        End Sub
        Private Sub lbsubex_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubex.ServerClick
            SubmitValue(True, 0)
            getVisible()
        End Sub
        Private Sub lbappex_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbappex.ServerClick
            SubmitValue(True, 1)
        End Sub
        Private Sub lbapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprove.ServerClick
            SubmitValue(False, 1)
            lbsubmit.Visible = False
            lbsubex.Visible = False
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approveid As Int16)
            Dim objatmtransfer As New BrinksArya.BusinessLogicLayer.AtmTransfer
            Dim ObjAtmhandedover As New BrinksArya.BusinessLogicLayer.atmHandedOver
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim AtmCompleted, AtmNotCompleted As Integer

            Try
                If Page.IsValid = True Then
                    'objatmonhold.atmid = Request.QueryString("id")
                    objatmtransfer.atmtransferid = Request.QueryString("id")
                    'If Request.QueryString("flg") = 1 Then
                    '    objatmonhold.atmid = ddlatm.SelectedItem.Value
                    '    objatmonhold.reasonid = Ddlatmreason.SelectedItem.Value
                    'Else
                    '    objatmonhold.atmid = 0
                    '    objatmonhold.reasonid = 0
                    'End If
                    objatmtransfer.branchidfrom = ddlbranchfrom.SelectedItem.Value
                    objatmtransfer.branchidto = ddlbranchto.SelectedItem.Value
                    objatmtransfer.oldatmid = ddlatm.SelectedItem.Value
                    objatmtransfer.newatmnumber = txtnewatmcode.Text
                    objatmtransfer.transferdate = objcommon.GetUSFormatDate(txttrfdate.Text)
                    objatmtransfer.reasonid = ddlreason.SelectedItem.Value
                    objatmtransfer.Remarks = txtremarks.Text
                    objatmtransfer.isapproved = approveid
                    objatmtransfer.AddedBy = Session("UserId")
                    objatmtransfer.isrejected = 0
                    ObjAtmhandedover.atmid = ddlatm.SelectedItem.Value
                    ObjAtmhandedover.HandedOverDate = objcommon.GetUSFormatDate(Me.txttrfdate.Text)
                    AtmNotCompleted = ObjAtmhandedover.GetAtmInRSCount
                    AtmCompleted = ObjAtmhandedover.GetAtmInRSCompCount

                    If AtmNotCompleted > 0 Or AtmCompleted > 0 Then
                        Me.lblmessage.Text = "<b><i><font color=red size=2>Atm Found in RouteSheet, You can not Transfer Atm</font></i></b>"
                        dVal = -1
                        If AtmNotCompleted > 0 Then
                            AtmNotC.Visible = True
                            AtmNotC.BindAtmInRS(ddlatm.SelectedValue.ToString, objcommon.GetUSFormatDate(txttrfdate.Text))
                            AtmNotC.title("Pending Atm Found in RouteSheet Before Transfer Date")
                        Else
                            AtmNotC.Visible = False
                        End If
                        If AtmCompleted > 0 Then
                            AtmC.Visible = True
                            AtmC.BindAtmInRSComp(ddlatm.SelectedValue.ToString, objcommon.GetUSFormatDate(txttrfdate.Text))
                            AtmC.title("Atm Found in RouteSheet After Transfer Date.")
                        Else
                            AtmC.Visible = False
                        End If
                    Else

                        lblmessage.Text = ""
                        If Request.QueryString("flg") = 1 Then
                            dVal = objatmtransfer.Save()
                            If dVal >= 0 Then
                                lblmessage.Text = REC_ADDED
                                objcommon.UpdateAtmForXml()
                                If approveid <> 1 Then

                                End If
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            objatmtransfer.atmtransferid = Request.QueryString("id")
                            objatmtransfer.oldatmid = lblatmno.Text
                            dVal = objatmtransfer.ApproveATM()
                            If dVal >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                                objcommon.UpdateAtmForXml()
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 3 Then
                            objatmtransfer.atmtransferid = Request.QueryString("id") '*****'
                            objatmtransfer.branchidfrom = lblbranchidfrom.Text
                            objatmtransfer.branchidto = lblbranchidto.Text
                            objatmtransfer.oldatmid = lblatmno.Text
                            objatmtransfer.newatmnumber = txtnewatmcode.Text
                            objatmtransfer.transferdate = objcommon.GetUSFormatDate(lbltodate.Text)
                            objatmtransfer.reasonid = ddlreason.SelectedItem.Value
                            objatmtransfer.Remarks = txtremarks.Text '

                            dVal = objatmtransfer.Edit()
                            If dVal >= 0 Then
                                lblmessage.Text = REC_ADDED
                                objcommon.UpdateAtmForXml()
                                If approveid <> 1 Then

                                End If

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
                    Dim obj1 As New BrinksArya.BusinessLogicLayer.Common
                    obj1.UpdateXml()
                    obj1.Dispose()
                    objatmtransfer.Dispose()
                    objcommon.Dispose()
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmtransfer.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
    End Class

End Namespace
