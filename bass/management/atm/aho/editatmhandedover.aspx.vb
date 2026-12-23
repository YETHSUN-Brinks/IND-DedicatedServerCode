Imports System.Text
Imports System.Web
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class editatmhandedover
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private countflg As String
        Private dVal As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtaddress As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlatm As System.Web.UI.WebControls.DropDownList


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim retval As Integer
            Master.Page.Title = "Edit Hand Over Approval"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then

                    ddlbranch.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("atmhandedover.aspx")
                    
                    
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If retval > 0 Then
                        Me.txtstatusdate.Attributes.Add("OnKeyPress", DATE_NUMBER)
                        'Prem -  Remove Temporary Validation of Handed Over Date, in near future its require dont delete the code 
                        'Me.txtstatusdate.Attributes.Add("OnBlur", DATE_CHECK & "('txtstatusdate','Handed Over');")
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")

                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlbank.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlatmnumber.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlatmreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = Now
                        bindbranch()
                        ddlbranch.ClearSelection()
                        If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        End If
                        'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        bindcustomer(Session("branchid"))
                        bindatm(-1, -1)
                        bindatmreason()
                        'If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                        If Session("IsApproveAllowed") = 0 Then lbapex.Visible = False
                        If Session("IsRejectAllowed") = 0 Then lbreject.Visible = False

                        'lblshortkey.Visible = False

                        If Editflg = 1 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding ATM Handed Over Information"
                                viewflag = True
                                lbreject.Visible = False
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(102, Session("GroupId")) 'HotKeylist Display
                                lbapex.Visible = Session("IsApproveAllowed")
                                acatm.Attributes.Add("href", "javascript:view('ctl00_CPH2_ddlatmnumber');")
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (retval And 16) / 16 Then
                                lbltitle.Text = "You Are Approve ATM Handed Over Information"
                                lblmodifiedby.Text = "Approve By"
                                lblmodifiedon.Text = "Approve On"
                                'Call GetValues()'This function Binds all dropDownlist'
                                Call GetValuesForApprove() 'This Function Binds only Label'
                                Call getVisiable()
                                lbsubmit.Value = "Approve"
                                lbSave.Value = "Approve &  Exit"
                                lbsubmit.Visible = Session("IsApproveAllowed")
                                lbSave.Visible = Session("IsRejectAllowed")
                                lbsubmit.Attributes.Add("accessKey", "a")
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(103, Session("GroupId")) 'HotKeylist Display
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 3 Then
                            If (retval And 4) / 4 Then
                                'Call GetValues() 'this function binds all the dropdownlist '
                                Call GetValuesForApprove() 'this Funtion Binds Only Label'
                                lbltitle.Text = "You are Modifing ATM Handed Over Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                lbreject.Visible = False
                                lblatmreason.Visible = False

                                'ddlatmnumber.Enabled = False
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(102, Session("GroupId")) 'HotKeylist Display

                                ' Prem -  Remove Temporary Validation of Handed Over Date, in near future its require dont delete the code 
                                ' Me.lbapex.Attributes.Add("OnClick", DATE_CHECK & "('txtstatusdate','Handed Over');")
                                ' Me.lbsubmit.Attributes.Add("OnClick", DATE_CHECK & "('txtstatusdate','Handed Over');")
                                ' Me.lbSave.Attributes.Add("OnClick", DATE_CHECK & "('txtstatusdate','Handed Over');")
                                viewflag = True
                                lbapex.Visible = Session("IsApproveAllowed")
                            Else
                                viewflag = False
                            End If
                        End If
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
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmHandedover.aspx');")
            End If
        End Sub

        Private Sub GetValues() 'This Function Binds Dropdownlist'
            Dim obj As New BrinksArya.BusinessLogicLayer.atmHandedOver
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmHandedOverCollection
            Try
                obj.WhereClause = " where atmdetailid = " & Request.QueryString("id")
                itm = obj.Get_atmHandedOver


                If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranch.ClearSelection()
                    ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True

                End If
                bindcustomer(itm(0).branchid)
                If Not ddlbank.Items.FindByValue(itm(0).customerid) Is Nothing Then
                    ddlbank.ClearSelection()
                    ddlbank.Items.FindByValue(itm(0).customerid).Selected = True

                End If
                bindatm(itm(0).branchid, itm(0).customerid)
                ddlatmnumber.ClearSelection()
                If Not ddlatmnumber.Items.FindByValue(itm(0).atmid) Is Nothing Then
                    ddlatmnumber.Items.FindByValue(itm(0).atmid).Selected = True

                End If
                bindatmreason()
                If Not ddlatmreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                    ddlatmreason.ClearSelection()
                    ddlatmreason.Items.FindByValue(itm(0).reasonid).Selected = True
                End If
                txtstatusdate.Text = objcommon.getBritishFormatDate(itm(0).handedoverdate)
                txtremarks.Text = itm(0).remarks

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Sub

        Private Sub GetValuesForApprove() 'This function binds only label not dropdownlist'
            Dim obj As New BrinksArya.BusinessLogicLayer.atmHandedOver
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmHandedOverCollection
            Try
                obj.WhereClause = " where atmdetailid = " & Request.QueryString("id")
                itm = obj.Get_atmHandedOver
                lblcustname.Text = itm(0).customername
                lblbranch.Text = itm(0).branchname
                lblatm.Text = itm(0).atmnumber
                Me.lblatmreason.Text = itm(0).reason
                Me.lblatmno.Text = itm(0).atmid
                Me.lblreasonid.Text = itm(0).reasonid
                acatm.Attributes.Add("href", "javascript:viewLbl(" & lblatmno.Text & ");")
                lbltodate.Text = objcommon.getBritishFormatDate(itm(0).handedoverdate)

                Call GetDisable()
                If Not ddlatmreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                    ddlatmreason.ClearSelection()
                    ddlatmreason.Items.FindByValue(itm(0).reasonid).Selected = True
                End If

                txtstatusdate.Text = objcommon.getBritishFormatDate(itm(0).handedoverdate)
                txtremarks.Text = itm(0).remarks

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Sub
        Sub GetDisable()
            ddlbank.Visible = False
            ddlbranch.Visible = False
            ddlatmnumber.Visible = False
            ddlatmreason.Visible = True
            'txtstatusdate.Visible = False
            Rangeddlbank.Enabled = False
            rangeddlbranch.Enabled = False
            Rangeddlatmnumber.Enabled = False
            'rgtxtstatusdate.Enabled = False
            imgatm.Visible = False
            imgcustomer.Visible = False
            imgbranch.Visible = False

            Requiredfieldvalidator26.Enabled = False
        End Sub
        Sub getVisiable()
            imgbranch.Visible = False
            imgcustomer.Visible = False
            imgatm.Visible = False
            ddlbank.Enabled = False
            ddlbranch.Enabled = False
            ddlatmnumber.Enabled = False
            ddlatmreason.Visible = False
            txtstatusdate.Visible = False
            lbltodate.Visible = True
            rangeatmreason.Enabled = False
            rgtxtstatusdate.Enabled = False

            'ddlatmreason.Visible = True
            lbapex.Visible = False
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, 0)
            lbapex.Visible = True
            lbreject.Visible = False
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True, 0)
            lbapex.Visible = True
        End Sub
        Private Sub lbapex_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapex.ServerClick
            SubmitValue(True, 1)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approveid As Integer)
            Dim ObjAtmhandedover As New BrinksArya.BusinessLogicLayer.atmHandedOver
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim AtmCompleted, AtmNotCompleted As Integer
            Try
                If Page.IsValid = True Then

                    ObjAtmhandedover.atmdetailid = Request.QueryString("id")
                    If Request.QueryString("flg") = 1 Then
                        ObjAtmhandedover.atmid = Me.ddlatmnumber.SelectedValue.ToString
                        ObjAtmhandedover.reasonid = Me.ddlatmreason.SelectedValue.ToString
                    Else
                        ObjAtmhandedover.atmid = 0
                        ObjAtmhandedover.reasonid = 0
                    End If
                    ObjAtmhandedover.HandedOverDate = objcommon.GetUSFormatDate(txtstatusdate.Text)

                    ObjAtmhandedover.remarks = txtremarks.Text
                    ObjAtmhandedover.AddedBy = Session("UserId")
                    ObjAtmhandedover.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    ObjAtmhandedover.isapproved = approveid
                    ObjAtmhandedover.statusid = ConfigurationManager.AppSettings("HandedOver")
                    ObjAtmhandedover.isrejected = 0

                    Dim ds As New DataSet
                    ds = ObjAtmhandedover.GetRouteSheetAtmDetails()

                    Dim ds1 As New DataSet
                    ds1 = ObjAtmhandedover.GetRouteSheetAtmLockDetails()
                    'If AtmNotCompleted > 0 Or AtmCompleted > 0 Or ds.Tables(0).Rows.Count > 0 Then
                    If ds1.Tables(0).Rows.Count > 0 Then
                        Me.lblmessage.Text = "<b><i><font color=red size=2>Atm Lock Open Found in RouteSheet, You can not Handover Atm</font></i></b>"
                        dVal = -1
                        lblRemarks.Visible = True
                        txtbRemarks.Visible = True
                        btnApply.Visible = True
                        'ATMList.Visible = True
                        ' ATMList.BindAtmInRS(ddlatmnumber.SelectedValue.ToString, objcommon.GetUSFormatDate(txtstatusdate.Text))
                        'Dim i As Integer = 0
                        dgdetail.DataSource = ds1
                        dgdetail.DataBind() 
                    ElseIf ds.Tables(0).Rows.Count > 0 Then
                        Me.lblmessage.Text = "<b><i><font color=red size=2>Atm Found in RouteSheet, You can not Handover Atm</font></i></b>"
                        dVal = -1
                        lblRemarks.Visible = True
                        txtbRemarks.Visible = True
                        btnApply.Visible = True
                        'ATMList.Visible = True
                        ' ATMList.BindAtmInRS(ddlatmnumber.SelectedValue.ToString, objcommon.GetUSFormatDate(txtstatusdate.Text))
                        'Dim i As Integer = 0
                        dgdetail.DataSource = ds
                        dgdetail.DataBind()
                    Else
                        dVal = 0
                        '  dgdetail.Visible = False
                        dgdetail.DataSource = ds
                        dgdetail.DataBind()
                        lblRemarks.Visible = False
                        txtbRemarks.Visible = False
                        btnApply.Visible = False
                        If Request.QueryString("flg") = 1 Then
                            dVal = ObjAtmhandedover.Save()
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
                            dVal = ObjAtmhandedover.ApproveATM
                            If dVal >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                                objcommon.UpdateAtmForXml()
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 3 Then
                            ObjAtmhandedover.atmdetailid = Request.QueryString("id") '*****'
                            ObjAtmhandedover.atmid = Me.lblatmno.Text  '*****'                 'This code is for reteieving values from Label not from Dropdownlist '
                            ObjAtmhandedover.HandedOverDate = objcommon.GetUSFormatDate(txtstatusdate.Text) '****' 
                            ObjAtmhandedover.reasonid = Me.ddlatmreason.SelectedValue.ToString '****'
                            ObjAtmhandedover.remarks = txtremarks.Text '
                            dVal = ObjAtmhandedover.Edit()

                            If dVal >= 0 Then
                                lblmessage.Text = REC_MODIDIED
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

                    Dim obj As New BrinksArya.BusinessLogicLayer.Common
                    obj.UpdateXml()
                    obj.Dispose()
                    ObjAtmhandedover.Dispose()
                    objcommon.Dispose()
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmHandedover.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
        Private Sub MessageBox(ByVal strMsg As String)
            Dim lbl As New Label
            lbl.Text = "<script language='javascript'>" & Environment.NewLine _
            & "window.alert(" & "'" & strMsg & "'" & ")</script>"
            ' add the label to the page to display the alert
            Page.Controls.Add(lbl)
        End Sub
        Private Sub MoveDive(ByVal strMsg As String)
            Dim lbl As New Label
            lbl.Text = "<script language='javascript'>" & Environment.NewLine _
            & "move(2940) </script>"
            Page.Controls.Add(lbl)
        End Sub

        Sub bindcustomer(ByVal branchid As Integer)
            Dim Objbank As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objbank.OrderBy = " Order by customername"
            Objbank.WhereClause = " where branchid=" & branchid
            ddlbank.DataSource = Objbank.GetBranchCustomer(True)
            ddlbank.DataBind()
            Objbank.Dispose()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Private Sub bindatm(ByVal branchid As Integer, ByVal customerid As Integer)


            ddlatmnumber.ClearSelection()
            Dim Objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim Query As String = "where branchid= " & branchid & " and customerid=" & customerid
            Try
                Objatm.WhereClause = Query
                Objatm.OrderBy = " Order by atmnumber"
                If Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 3 Then
                    ddlatmnumber.DataSource = Objatm.GetAtmEditHandOver
                Else
                    ddlatmnumber.DataSource = Objatm.GetAtmHandOver()
                End If
                ddlatmnumber.DataBind()
                Objatm.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub bindatmreason()
            ddlatmreason.ClearSelection()
            Try
                Dim strQuery As New StringBuilder
                Dim Objatmreason As New BASS.BrinksArya.BusinessLogicLayer.atmReason
                Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

                Objatmreason.OrderBy = " Order by reason"
                ddlatmreason.DataSource = Objatmreason.Get_atmReason(True)
                ddlatmreason.DataBind()
                Objatmreason.Dispose()
                ObjCommon.Dispose()

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub ddlbank_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbank.SelectedIndexChanged
            bindatm(ddlbranch.SelectedItem.Value, ddlbank.SelectedItem.Value)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindcustomer(ddlbranch.SelectedItem.Value)
            bindatm(-1, -1)
            'bindatmreason()
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            'Server.Transfer(ERROR_PAGE)
            Server.Transfer("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            'Server.Transfer(ERROR_PAGE)
            Server.Transfer("../../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub

        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function

        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Public Function GetLock(ByVal lock As Boolean) As String
            If lock = True Then
                Return "Yes"
            Else
                Return "No"
            End If
        End Function

        Private Sub dgdetail_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgdetail.ItemDataBound
            Dim cmddel As ImageButton
            Dim atmdetailid As Integer
            Dim Altcol As String

            Dim lbldel As Label
            Dim txtRemarks As TextBox


            Select Case e.Item.ItemType
                Case ListItemType.Header

                Case ListItemType.Item
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return ValidateNConfirm(this);")
                    txtRemarks = CType(e.Item.FindControl("lblRemark"), TextBox)
                    lbldel = CType(e.Item.FindControl("lblIsDelete"), Label)
                    If lbldel.Text = "1" Then
                        cmddel.Visible = True
                        txtRemarks.Visible = True
                    End If
                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return ValidateNConfirm(this);")
                    txtRemarks = CType(e.Item.FindControl("lblRemark"), TextBox)
                    lbldel = CType(e.Item.FindControl("lblIsDelete"), Label)
                    If lbldel.Text = "1" Then
                        cmddel.Visible = True
                        txtRemarks.Visible = True
                    End If
            End Select

        End Sub

        Public Sub dgatm_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgdetail.DeleteCommand
            Dim Obj As New BrinksArya.BusinessLogicLayer.atmHandedOver
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Dim dailyrunatmid, atmid As Integer
            Dim DailyrunId, delRemarks As String
            Dim rundate As Date = ObjCommon.GetUSFormatDate(CType(e.Item.FindControl("lblrundate"), Label).Text)

            dailyrunatmid = dgdetail.DataKeys(e.Item.ItemIndex)
            atmid = Convert.ToInt32(CType(e.Item.FindControl("lblatmid"), Label).Text)
            DailyrunId = CType(e.Item.FindControl("lbldailyrunid"), Label).Text
            delRemarks = CType(e.Item.FindControl("lblRemark"), TextBox).Text
           
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try

                Obj.atmid = atmid
                ExceptionId = Obj.DeleteATmFromRoute(rundate, dailyrunatmid, DailyrunId, Session("UserId"), delRemarks)
                If ExceptionId = -3 Then
                    'ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                    ErrMsg = "VCB Exists for selected route."
                    RegisterClientScriptBlock("scr", ErrMsg)
                    'lblmessage.Text = ErrMsg
                    'lblmessage.Visible = True
                ElseIf ExceptionId = -2 Then

                    'ErrMsg = "MVR Generated for selected route."
                    ErrMsg = "<script language=JavaScript>alert('MVR Generated for selected route.')</script>"
                    'RefreshGrid(Me.ddlatmnumber.SelectedValue.ToString, ObjCommon.GetUSFormatDate(txtstatusdate.Text))
                    RegisterClientScriptBlock("scr", ErrMsg)
                   
                ElseIf ExceptionId = -1 Then

                    ErrMsg = "Flm call exists for selected route."

                    'RefreshGrid(Me.ddlatmnumber.SelectedValue.ToString, ObjCommon.GetUSFormatDate(txtstatusdate.Text))
                    RegisterClientScriptBlock("scr", ErrMsg)
                    'lblmessage.Text = ErrMsg
                    'lblmessage.Visible = True
                Else
                    'Call bindatm(Nothing) ' Binds the datagrid with remainig record                    
                    ErrMsg = "<script language=JavaScript>alert('Selected Route deleted successfully.')</script>"
                    RegisterClientScriptBlock("scr", ErrMsg)
                    RefreshGrid(Me.ddlatmnumber.SelectedValue.ToString, ObjCommon.GetUSFormatDate(txtstatusdate.Text))
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Dim obj1 As New BrinksArya.BusinessLogicLayer.Common
                obj1.UpdateXml()
                Obj.Dispose()
                ObjCommon.Dispose()
                'If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Public Sub RefreshGrid(ByVal atmid As Integer, ByVal handoverdate As Date)
            Dim ObjAtmhandedover As New BrinksArya.BusinessLogicLayer.atmHandedOver
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            ObjAtmhandedover.atmid = Me.ddlatmnumber.SelectedValue.ToString
            ObjAtmhandedover.HandedOverDate = objcommon.GetUSFormatDate(txtstatusdate.Text)
            Dim ds As New DataSet
            ds = ObjAtmhandedover.GetRouteSheetAtmDetails()
            If ds.Tables(0).Rows.Count > 0 Then
                Me.lblmessage.Text = "<b><i><font color=red size=2>Atm Found in RouteSheet, You can not Handover Atm</font></i></b>"
                dVal = -1
                lblRemarks.Visible = True
                txtbRemarks.Visible = True
                btnApply.Visible = True

                dgdetail.DataSource = ds
                dgdetail.DataBind()
            Else
                dgdetail.DataSource = ds
                dgdetail.DataBind()
                lblRemarks.Visible = False
                txtbRemarks.Visible = False
                btnApply.Visible = False
            End If

        End Sub

    End Class

End Namespace
