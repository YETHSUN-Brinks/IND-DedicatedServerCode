Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Namespace BASS
    Public Class editatmonhold
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        'Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        ' Protected WithEvents vsholdcode As System.Web.UI.WebControls.ValidationSummary
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        'Protected WithEvents txtsalesrepresentative As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator

        Protected WithEvents Requiredfieldvalidator10 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator11 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator12 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator13 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlDdlatmreason As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator14 As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim retval As Integer
            Dim objAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            'Put user code to initialize the page here
            Master.Page.Title = "Edit Temporary Susp/Hold"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then

                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("atmonhold.aspx")

                    
                    ' Session("IsApproveAllowed") = (retval And 16) / 16
                    ' Session("IsRejectAllowed") = (retval And 32) / 32
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If retval > 0 Then

                        ' Me.txtonholddate.Attributes.Add("OnBlur", DATE_CHECK + "('txtonholddate','On Hold');")
                        Me.txtonholddate.Attributes.Add("OnKeyPress", DATE_NUMBER)
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")

                        Me.ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlatm.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.Ddlatmreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME

                        'If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                        '    'lbreject.Visible = False
                        '    getVisible()
                        'End If
                        If Session("IsApproveAllowed") = 0 Then
                            lbapex.Visible = False
                            lbap.Visible = False
                        End If
                        If Session("IsRejectAllowed") = 0 Then lbreject.Visible = False

                        If Editflg = 1 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding ATM On Hold Information"
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(202, Session("GroupId"))
                                viewflag = True
                                lbreject.Visible = False
                                lbapex.Visible = Session("IsApproveAllowed")
                                Call bindbranch()
                                If Not company.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    company.Items.FindByValue(Session("branchid")).Selected = True
                                End If

                                Call bindcustomername(Session("branchid"))
                                Call bindatm(-1, -1)
                                acatm.Attributes.Add("href", "javascript:view('ctl00_CPH2_ddlatm');")
                                Call bindatmreason()

                            Else
                                viewflag = False
                            End If

                        ElseIf Editflg = 2 Then
                            If (retval And 16) / 16 Then
                                lbltitle.Text = "You are Approving ATM On Hold Information"
                                lblmodifiedby.Text = "Approve By"
                                lblmodifiedon.Text = "Approve On"
                                'Call GetValues()'This function Binds all dropDownlist'
                                Call GetValuesForApprove() 'This Function Binds only Label'
                                Call getApproveVisible()
                                Call getVisible()
                                'lbreject.Visible = True
                                lbsubmit.Value = "Approve"
                                lbSave.Value = "Approve &  Exit"
                                lbsubmit.Visible = Session("IsApproveAllowed")
                                lbSave.Visible = Session("IsRejectAllowed")
                                lbsubmit.Attributes.Add("accessKey", "a")
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(203, Session("GroupId"))
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 3 Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are Modified ATM On Hold Information"
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(202, Session("GroupId"))
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                'Call GetValues()'This function Binds all dropDownlist'
                                Call GetValuesForApprove() 'This Function Binds only Label'
                                lblatmreason.Visible = False
                                '    Me.lbap.Attributes.Add("OnClick", DATE_CHECK + "('txtonholddate','On Hold');")
                                '  Me.lbapex.Attributes.Add("OnClick", DATE_CHECK + "('txtonholddate','On Hold');")
                                '   Me.lbSave.Attributes.Add("OnClick", DATE_CHECK + "('txtonholddate','On Hold');")
                                ' Me.lbsubmit.Attributes.Add("OnClick", DATE_CHECK + "('txtonholddate','On Hold');")
                                'lbreject.Visible = False
                                ' ddlatm.Enabled = False
                                lbapex.Visible = Session("IsApproveAllowed")
                                lbreject.Visible = False
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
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
                btnclose.Attributes.Add("onclick", "cancelme('AtmOnHold.aspx');")
            End If
        End Sub
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            company.DataSource = Objbranch.Getbranch(True)
            company.DataBind()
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
        Private Sub GetValues()
            Dim com As New BrinksArya.BusinessLogicLayer.Common
            Dim obj As New BrinksArya.BusinessLogicLayer.atmOnHold
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmOnHoldCollection

            obj.WhereClause = " where atmdetailid = " & Request.QueryString("id")
            itm = obj.Get_atmOnhold

            Call bindbranch()

            If Not company.Items.FindByValue(itm(0).branchid) Is Nothing Then
                company.ClearSelection()
                company.Items.FindByValue(itm(0).branchid).Selected = True
                'company.SelectedValue = itm(0).branchid
            End If
            Call bindcustomername(itm(0).branchid)
            If Not ddlcustomer.Items.FindByValue(itm(0).customerid) Is Nothing Then
                ddlcustomer.ClearSelection()
                ddlcustomer.Items.FindByValue(itm(0).customerid).Selected = True
                'ddlcustomer.SelectedValue = itm(0).customerid
            End If

            bindatm(itm(0).branchid, itm(0).customerid)
            bindatmreason()
            If Not ddlatm.Items.FindByValue(itm(0).atmid) Is Nothing Then
                ddlatm.ClearSelection()
                ddlatm.Items.FindByValue(itm(0).atmid).Selected = True

                'ddlatm.SelectedValue = itm(0).atmid
            End If
            If Not Ddlatmreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then

                Ddlatmreason.Items.FindByValue(itm(0).reasonid).Selected = True
                'ddlatmreason.SelectedValue = itm(0).reasonid
            End If
            txtonholddate.Text = com.getBritishFormatDate(itm(0).onholddate)
            'txtonholddate.Text = CType(itm(0).onholddate, Date)
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            com.Dispose()
            itm.Clear()
           
        End Sub
        Private Sub GetValuesForApprove() 'This function binds only label not dropdownlist'
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim obj As New BrinksArya.BusinessLogicLayer.atmOnHold
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmOnHoldCollection

            Try
                obj.WhereClause = " where atmdetailid = " & Request.QueryString("id")
                itm = obj.Get_atmOnhold
                lblcustname.Text = itm(0).customername
                lblbranch.Text = itm(0).branchname
                lblatm.Text = itm(0).atmnumber
                Me.lblatmreason.Text = itm(0).reason
                Me.lblatmno.Text = itm(0).atmid
                Me.lblreasonid.Text = itm(0).reasonid
                acatm.Attributes.Add("href", "javascript:viewLbl(" & lblatmno.Text & ");")
                lbltodate.Text = objcommon.getBritishFormatDate(itm(0).onholddate)

                Call GetDisable()
                Call bindatmreason()
                If Not Ddlatmreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then

                    Ddlatmreason.Items.FindByValue(itm(0).reasonid).Selected = True
                    'ddlatmreason.SelectedValue = itm(0).reasonid
                End If

                txtonholddate.Text = objcommon.getBritishFormatDate(itm(0).onholddate)
                txtremarks.Text = itm(0).remarks

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Sub
        Sub GetDisable()
            company.Visible = False
            ddlcustomer.Visible = False
            ddlatm.Visible = False
            
            imgatm.Visible = False
            Rangevalidator1.Enabled = False
            Rngddlcustomer.Enabled = False
            Rngonholddate.Enabled = False
            'rangeatmreason.Enabled = False
            imgcustomer.Visible = False
            'imgbranch.Visible = False

            'Requiredfieldvalidator26.Enabled = False
        End Sub
        Sub getVisible()
            lbapex.Visible = False
            lbap.Visible = False

            Me.lbltodate.Visible = True
            'imgbranch.Visible = False
            imgcustomer.Visible = False
            imgatm.Visible = False


            ddlcustomer.Enabled = False
            company.Enabled = False
            ddlatm.Enabled = False
            rfvcallclass.Enabled = True
            Rngatmreason.Enabled = True
            txtonholddate.Visible = False
            lbltodate.Visible = True
            lbapex.Visible = False
            'lbreject.Visible = False
        End Sub
        Sub getApproveVisible()
            imgcustomer.Visible = False
            imgatm.Visible = False
            ddlcustomer.Enabled = False
            company.Enabled = False
            ddlatm.Enabled = False
            Ddlatmreason.Visible = False
            txtonholddate.Visible = False
            rfvcallclass.Enabled = False
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            dVal = -1
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, 0)
            getVisible()
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True, 0)
            getVisible()
        End Sub
        Private Sub lbapex_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapex.ServerClick
            SubmitValue(True, 1)
        End Sub
        Private Sub lbap_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbap.ServerClick
            SubmitValue(False, 1)
            'lbsubmit.Visible = False
            'lbsave.Visible = False
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approveid As Int16)
            Dim objatmonhold As New BrinksArya.BusinessLogicLayer.atmOnHold
            Dim ObjAtmhandedover As New BrinksArya.BusinessLogicLayer.atmHandedOver
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim AtmCompleted, AtmNotCompleted As Integer
            Try
                If Page.IsValid = True Then
                    ' objatmonhold.atmid = Request.QueryString("id")
                    objatmonhold.atmdetailid = Request.QueryString("id")
                    objatmonhold.onholddate = objcommon.GetUSFormatDate(Me.txtonholddate.Text)
                    If Request.QueryString("flg") = 1 Then
                        objatmonhold.atmid = ddlatm.SelectedItem.Value
                        objatmonhold.reasonid = Ddlatmreason.SelectedItem.Value
                    Else
                        objatmonhold.atmid = 0
                        objatmonhold.reasonid = 0
                    End If

                    ' objatmonhold.reasonid = Ddlatmreason.SelectedValue.ToString 'Ddlatmreason.SelectedItem.Value
                    objatmonhold.remarks = txtremarks.Text
                    objatmonhold.AddedBy = Session("UserId")
                    objatmonhold.ModifiedBy = Session("UserId")
                    objatmonhold.isapproved = approveid
                    objatmonhold.isrejected = 0
                   
                    'ObjAtmhandedover.atmid = ddlatm.SelectedItem.Value
                    ObjAtmhandedover.HandedOverDate = objcommon.GetUSFormatDate(Me.txtonholddate.Text)
                    AtmNotCompleted = ObjAtmhandedover.GetAtmInRSCount
                    AtmCompleted = ObjAtmhandedover.GetAtmInRSCompCount



                    If AtmNotCompleted > 0 Or AtmCompleted > 0 Then
                        Me.lblmessage.Text = "<b><i><font color=red size=2>Atm Found in RouteSheet, You can not Hold Atm</font></i></b>"
                        dVal = -1
                        If AtmNotCompleted > 0 Then
                            AtmNotC.Visible = True
                            AtmNotC.BindAtmInRS(ddlatm.SelectedValue.ToString, objcommon.GetUSFormatDate(txtonholddate.Text))
                            AtmNotC.title("Pending Atm Found in RouteSheet Before On Hold Date")
                        Else
                            AtmNotC.Visible = False
                        End If
                        If AtmCompleted > 0 Then
                            AtmC.Visible = True
                            AtmC.BindAtmInRSComp(ddlatm.SelectedValue.ToString, objcommon.GetUSFormatDate(txtonholddate.Text))
                            AtmC.title("Atm Found in RouteSheet After On Hold Date.")
                        Else
                            AtmC.Visible = False
                        End If
                    Else

                        lblmessage.Text = ""
                        If Request.QueryString("flg") = 1 Then
                            dVal = objatmonhold.Save()
                            If dVal >= 0 Then
                                lblmessage.Text = REC_ADDED
                                objcommon.UpdateAtmForXml()
                                If approveid <> 1 Then

                                End If
                                If lbreject.Visible = True Then
                                    lbreject.Disabled = True
                                End If
                                lbap.Disabled = True
                                lbapex.Disabled = True
                                lbSave.Disabled = True
                                lbsubmit.Disabled = True
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            dVal = objatmonhold.ApproveATM()
                            If dVal >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                                objcommon.UpdateAtmForXml()
                                If lbreject.Visible = True Then
                                    lbreject.Disabled = True
                                End If
                                lbap.Disabled = True
                                lbapex.Disabled = True
                                lbSave.Disabled = True
                                lbsubmit.Disabled = True
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS

                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 3 Then
                            objatmonhold.atmdetailid = Request.QueryString("id") '*****'
                            objatmonhold.atmid = Me.lblatmno.Text  '*****'                 'This code is for reteieving values from Label not from Dropdownlist '
                            objatmonhold.onholddate = objcommon.GetUSFormatDate(txtonholddate.Text) '****' 
                            objatmonhold.reasonid = Ddlatmreason.SelectedItem.Value
                            objatmonhold.remarks = txtremarks.Text '
                            dVal = objatmonhold.Edit()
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
                    Dim obj1 As New BrinksArya.BusinessLogicLayer.Common
                    obj1.UpdateXml()
                    obj1.Dispose()
                    objatmonhold.Dispose()
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmonHold.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
        Private Sub company_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles company.SelectedIndexChanged
            bindcustomername(company.SelectedItem.Value)
            bindatm(0, 0)
            'bindatmreason()
        End Sub
        Private Sub bindatmreason()

            Dim strQuery As New StringBuilder
            Dim Objatmreason As New BASS.BrinksArya.BusinessLogicLayer.atmReason
            Objatmreason.OrderBy = " Order by reason"
            Objatmreason.WhereClause = strQuery.ToString
            Ddlatmreason.DataSource = Objatmreason.Get_atmReason(True)
            Ddlatmreason.DataBind()
            Objatmreason.Dispose()
           
        End Sub
        Private Sub bindatm(ByVal BranchId As Integer, ByVal CustomerId As Integer)
            ddlatm.ClearSelection()
            Dim Objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim Objholdatm As New BASS.BrinksArya.BusinessLogicLayer.OnHoldAtm
            Dim Query As String = "where branchid= " & BranchId & " and customerid=" & CustomerId
            Objholdatm.OrderBy = " Order by atmnumber"

            If Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 3 Then
                Objholdatm.WhereClause = Query
                ddlatm.DataSource = Objholdatm.GetEditonholdatm
            Else
                Objholdatm.WhereClause = Query
                ddlatm.DataSource = Objholdatm.Getonholdatm()
            End If
            ddlatm.DataBind()
            Objatm.Dispose()
            Objholdatm.Dispose()

        End Sub
        Private Sub ddlcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcustomer.SelectedIndexChanged
            bindatm(company.SelectedItem.Value, ddlcustomer.SelectedItem.Value)
        End Sub
    End Class
End Namespace
