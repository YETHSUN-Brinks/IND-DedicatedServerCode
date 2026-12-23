'*******************************************************************
'Created By     : Anil Morkar
'Created On     : 01/02/2006
'Path           : /management/atm/aresume/editatmonresume.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editatmonresume.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Data.SqlClient
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer

Namespace BASS
    Public Class editatmonresume
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        'Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator3 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator4 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        'Protected WithEvents txtsalesrepresentative As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator
        'Protected WithEvents ddlstatus As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator10 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator11 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator12 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator13 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlDdlatmreason As System.Web.UI.WebControls.DropDownList

        Protected WithEvents txtatmcode As System.Web.UI.WebControls.TextBox

        Protected WithEvents Requiredfieldvalidator14 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator15 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator16 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator17 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator18 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator19 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Radiobutton4 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton5 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Requiredfieldvalidator20 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator21 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator22 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator23 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator24 As System.Web.UI.WebControls.RequiredFieldValidator

        Protected WithEvents Requiredfieldvalidator25 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator26 As System.Web.UI.WebControls.RequiredFieldValidator

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = "Resume Approval"

            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then

                    Me.ddlbranch.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("atmonresume.aspx")


                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()


                    If RetVal > 0 Then
                        'Me.txtonresumedate.Attributes.Add("OnBlur", DATE_CHECK + "('txtonResumedate','On Resume');")
                        ' Me.txtonResumedate.Attributes.Add("OnBlur", "return datecheck();")
                        Me.txtonResumedate.Attributes.Add("OnKeyPress", DATE_NUMBER)
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        '  Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ' Me.ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ' Me.ddlatm.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ' Me.Ddlatmreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        txtmodifiedby.Text = Session("UserName")
                        Call bindbranch()
                        ddlbranch.ClearSelection()

                        If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        End If

                        Call bindcustomername(Session("branchid"))
                        Call bindatm(-1, -1)
                        Call bindatmreason()
                        'If Session("GroupId") <> ConfigurationManager.AppSettings("cscadminid") Then
                        '      getVisible()
                        'End If
                        If Session("IsApproveAllowed") = 0 Then
                            lbapex.Visible = False
                            lbap.Visible = False
                        End If
                        If Session("IsRejectAllowed") = 0 Then lbreject.Visible = False
                        If Editflg = 1 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding ATM Resume Information"
                                viewflag = True
                                lbreject.Visible = False
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(302, Session("GroupId"))
                                acatm.Attributes.Add("href", "javascript:view('ctl00_CPH2_ddlatm');")
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are Approving ATM Resume Information"
                                lblmodifiedby.Text = "Approve By"
                                lblmodifiedon.Text = "Approve On"
                                'Call GetValues()'This function Binds all dropDownlist'
                                Call GetValuesForApprove() 'This Function Binds only Label'
                                getApproveVisible()
                                getVisible()
                                Ddlatmreason.Visible = False
                                'lbreject.Visible = True
                                lbsubmit.Value = "Approve"
                                lbSave.Value = "Approve &  Exit"
                                lbsubmit.Attributes.Add("accessKey", "a")
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(303, Session("GroupId"))
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 3 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are Modifing ATM Resume Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                'Call GetValues()'This function Binds all dropDownlist'
                                Call GetValuesForApprove()
                                lblatmreason.Visible = False 'This Function Binds only Label'
                                'Me.lbap.Attributes.Add("onClick", DATE_CHECK + "('txtonResumedate','On Resume');")
                                'Me.lbapex.Attributes.Add("onClick", DATE_CHECK + "('txtonResumedate','On Resume');")
                                'Me.lbsave.Attributes.Add("onClick", DATE_CHECK + "('txtonResumedate','On Resume');")
                                'Me.lbsubmit.Attributes.Add("onClick", DATE_CHECK + "('txtonResumedate','On Resume');")
                                ' Me.lbap.Attributes.Add("onclick", "return datecheck();")
                                ' Me.lbapex.Attributes.Add("onclick", "return datecheck();")
                                ' Me.lbSave.Attributes.Add("onclick", "return datecheck();")
                                ' Me.lbsubmit.Attributes.Add("onclick", "return datecheck();")
                                'lbreject.Visible = False
                                'ddlatm.Enabled = False
                                lblhotkey.Text = GlobelFunction.HotkeylistAll(302, Session("GroupId"))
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
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('AtmOnResume.aspx');")
            End If
        End Sub
        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub bindcustomername(ByVal branchid As Integer)
            Dim Objcustomername As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objcustomername.OrderBy = " Order by customername"
            Objcustomername.WhereClause = " where branchid =" & branchid
            ddlcustomer.DataSource = Objcustomername.GetBranchCustomer(True)
            ddlcustomer.DataBind()
            Objcustomername.Dispose()
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.atmonresume
            Dim com As New BrinksArya.BusinessLogicLayer.Common
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmOnResumeCollection
            Try
                obj.WhereClause = " where atmdetailid = " & Request.QueryString("id")
                itm = obj.Get_atmonresume
                If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranch.ClearSelection()
                    ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
                    'ddlbranch.SelectedValue = itm(0).branchid
                End If
                If Not ddlcustomer.Items.FindByValue(itm(0).customerid) Is Nothing Then
                    ddlcustomer.ClearSelection()
                    ddlcustomer.Items.FindByValue(itm(0).customerid).Selected = True
                    'ddlcustomer.SelectedValue = itm(0).customerid
                End If
              
                bindatm(itm(0).customerid, itm(0).branchid)
                'bindatmreason()
                If Not ddlatm.Items.FindByValue(itm(0).atmid) Is Nothing Then
                    ddlatm.ClearSelection()
                    ddlatm.Items.FindByValue(itm(0).atmid).Selected = True

                End If
                If Not Ddlatmreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                    Ddlatmreason.ClearSelection()
                    Ddlatmreason.Items.FindByValue(itm(0).reasonid).Selected = True
                    'ddlatmreason.SelectedValue = itm(0).reasonid
                End If
                'txtonresumedate.Text = CType(itm(0).onresumedate, Date)
                txtonResumedate.Text = com.getBritishFormatDate(itm(0).onresumedate)
                txtremarks.Text = itm(0).remarks

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                com.Dispose()
            End Try
        End Sub
        Private Sub GetValuesForApprove() 'This function binds only label not dropdownlist'
            Dim obj As New BrinksArya.BusinessLogicLayer.atmonresume
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmOnResumeCollection

            Try
                obj.WhereClause = " where atmdetailid = " & Request.QueryString("id")
                itm = obj.Get_atmonresume
                lblcustname.Text = itm(0).customername
                lblbranch.Text = itm(0).branchname
                lblatm.Text = itm(0).atmnumber
                Me.lblatmreason.Text = itm(0).reason
                Me.lblatmno.Text = itm(0).atmid
                Me.lblreasonid.Text = itm(0).reasonid
                acatm.Attributes.Add("href", "javascript:viewLbl(" & lblatmno.Text & ");")
                lbltodate.Text = objcommon.getBritishFormatDate(itm(0).onresumedate)

                Call GetDisable()
                If Not Ddlatmreason.Items.FindByValue(itm(0).reasonid) Is Nothing Then
                    Ddlatmreason.ClearSelection()
                    Ddlatmreason.Items.FindByValue(itm(0).reasonid).Selected = True
                    'ddlatmreason.SelectedValue = itm(0).reasonid
                End If
                txtonResumedate.Text = objcommon.getBritishFormatDate(itm(0).onresumedate)
                txtremarks.Text = itm(0).remarks

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Sub
        Sub GetDisable()

            ddlbranch.Visible = False
            ddlcustomer.Visible = False
            Ddlatmreason.Visible = True

            'ddlatmreason.Visible = False
            ddlatm.Visible = False
            imgatm.Visible = False
            imgbranch.Visible = False
            imgcustomer.Visible = False
            'Rngatmreason.Enabled = False
            'rfvcallclass.Enabled = False
            RngonResumedate.Enabled = False
            Rngddlcustomer.Enabled = False
            Rngddlbranch.Enabled = False


            'Requiredfieldvalidator26.Enabled = False
        End Sub
        Private Sub getVisible()
            lbapex.Visible = False
            lbap.Visible = False
            txtonResumedate.Visible = False
            lbltodate.Visible = True
            'lbreject.Visible = False
        End Sub
        Private Sub getApproveVisible()
            imgbranch.Visible = False
            imgcustomer.Visible = False
            imgatm.Visible = False
            ddlcustomer.Enabled = False
            ddlbranch.Enabled = False
            ddlatm.Enabled = False
            Ddlatmreason.Enabled = False
            txtonResumedate.Enabled = False
            Rngatmreason.Enabled = False

        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -1
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dVal = -1
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, 0)
            getVisible()
            lbsubmit.Disabled = True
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
            lbsubmit.Visible = False
            lbSave.Visible = False
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approveid As Integer)
            Dim objatmonresume As New BrinksArya.BusinessLogicLayer.atmonresume
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    ' objatmonresume.atmid = Request.QueryString("id")
                    objatmonresume.atmdetailid = Request.QueryString("id")
                    objatmonresume.onresumedate = objcommon.GetUSFormatDate(Me.txtonResumedate.Text)
                    If Request.QueryString("flg") = 1 Then
                        objatmonresume.atmid = ddlatm.SelectedItem.Value
                        objatmonresume.reasonid = Ddlatmreason.SelectedItem.Value
                    Else
                        objatmonresume.atmid = 0
                        objatmonresume.reasonid = 0
                    End If



                    objatmonresume.remarks = txtremarks.Text
                    objatmonresume.AddedBy = Session("UserId")
                    objatmonresume.ModifiedBy = Session("UserId")
                    objatmonresume.isapproved = approveid
                    objatmonresume.isrejected = 0
                    lblmessage.Text = ""

                    If Request.QueryString("flg") = 1 Then
                        dVal = objatmonresume.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                            objcommon.UpdateAtmForXml()
                            If approveid <> 1 Then

                            End If
                            lbap.Disabled = True
                            lbapex.Disabled = True
                            If lbreject.Visible = True Then
                                lbreject.Disabled = True
                            End If
                            lbSave.Disabled = True
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = objatmonresume.ApproveATM()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            objcommon.UpdateAtmForXml()

                            lbap.Disabled = True
                            lbapex.Disabled = True
                            If lbreject.Visible = True Then
                                lbreject.Disabled = True
                            End If
                            lbSave.Disabled = True

                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 3 Then
                        objatmonresume.atmdetailid = Request.QueryString("id") '*****'
                        objatmonresume.atmid = Me.lblatmno.Text  '*****'                 'This code is for reteieving values from Label not from Dropdownlist '
                        objatmonresume.onresumedate = objcommon.GetUSFormatDate(txtonResumedate.Text) '****' 
                        objatmonresume.reasonid = Ddlatmreason.SelectedItem.Value
                        objatmonresume.remarks = txtremarks.Text '
                        dVal = objatmonresume.Edit()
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
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    Dim obj As New BrinksArya.BusinessLogicLayer.Common
                    obj.UpdateXml()
                    obj.Dispose()
                    objatmonresume.Dispose()
                    objcommon.Dispose()

                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmonresume.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindcustomername(ddlbranch.SelectedItem.Value)
            'bindatm()
            'bindatmreason()
        End Sub
        Private Sub bindatmreason()
            Ddlatmreason.ClearSelection()

            Dim strQuery As New StringBuilder
            Dim Objatmreason As New BASS.BrinksArya.BusinessLogicLayer.atmReason
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objatmreason.OrderBy = " Order by reason"
            Objatmreason.WhereClause = strQuery.ToString
            Ddlatmreason.DataSource = Objatmreason.Get_atmReason(True)
            Ddlatmreason.DataBind()
            Objatmreason.Dispose()

            
        End Sub
        Private Sub bindatm(ByVal customerid As Integer, ByVal branchid As Integer)
            '  ddlatm.ClearSelection()
            Dim Objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim Objholdatm As New BASS.BrinksArya.BusinessLogicLayer.OnHoldAtm
            Dim Query As String = "where customerid = " & customerid & " and branchid= " & branchid
            Objholdatm.OrderBy = " Order by atmnumber"
            Dim strQuery As New StringBuilder
            'Objatm.WhereClause = " where isapproved=1 and bankid = " & customerid & " and cashbranchid= " & branchid
            If Request.QueryString("flg") = 2 Or Request.QueryString("flg") = 3 Then
                Objholdatm.WhereClause = Query
                ddlatm.DataSource = Objholdatm.GetEditonResumeatm
            Else
                Objholdatm.WhereClause = Query
                ddlatm.DataSource = Objholdatm.GetonResumeatm()
            End If
            ddlatm.DataBind()
            Objatm.Dispose()
            Objholdatm.Dispose()


        End Sub

        Private Sub ddlcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcustomer.SelectedIndexChanged
            bindatm(ddlcustomer.SelectedItem.Value, ddlbranch.SelectedItem.Value)
        End Sub


    End Class

End Namespace
