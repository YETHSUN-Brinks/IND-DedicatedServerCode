Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class editatmlock
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean = True
        Private dval, approve_flg As Integer
        Protected WithEvents rfdist As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents ddlbillcust As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Rangevalidator4 As System.Web.UI.WebControls.RangeValidator
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents panel2 As System.Web.UI.WebControls.Panel
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtcostctr As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvatm As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcustomer As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlcachbranch As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator15 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcompany As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtmhlocknumber As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator21 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlsecurity As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlstatus1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Textbox1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator11 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtatmndescr As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtsystem As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator27 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rbmhlock As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbsnglock As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbfixed As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbroute As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton1 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton2 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton3 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton9 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton10 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton11 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton12 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Textbox4 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Dropdownlist8 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Rangevalidator1 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rvreszone As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rvatm As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rfvsdt As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            'Put user code to initialize the page here
            Dim RetVal As Long
            Master.Page.Title = "Edit Lock Information"
            Try
                If Not Page.IsPostBack Then

                    RegistercloseScript()
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("atm.aspx")

                    'Session("IsApproveAllowed") = (RetVal And 16) / 16
                    lbapprove.Visible = False
                    If RetVal > 0 Then

                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        Me.rbumhlock.Attributes.Add("onClick", "getLock();")
                        Me.rbufixed.Attributes.Add("onClick", "getLock();")
                        Me.rbusnglock.Attributes.Add("onClick", "getLock();")
                        Me.rbrouter.Attributes.Add("onClick", "getLock();")
                        Me.rbuperto.Attributes.Add("onClick", "getLock();")
                        Me.rbuSecuram.Attributes.Add("onClick", "getLock();")
                        Me.rbroutef.Attributes.Add("onClick", "getLock();")
                        Me.cbislower.Attributes.Add("onClick", "getLowerLock();")
                        Me.rblmhlock.Attributes.Add("onClick", "getLower();")
                        Me.rblsnglock.Attributes.Add("onClick", "getLower();")
                        Me.rblfixed.Attributes.Add("onClick", "getLower();")
                        Me.rblroutef.Attributes.Add("onClick", "getLower();")
                        Me.rblrouter.Attributes.Add("onClick", "getLower();")
                        Me.lbsubmit.Attributes.Add("onClick", "return getLowerNumber();")
                        Me.lbSave.Attributes.Add("onClick", "return getLowerNumber();")
                        Me.lbapprove.Attributes.Add("onClick", "return getLowerNumber();")
                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding ATM Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"

                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying ATM Information"
                                lblatmid.Text = Request.QueryString("atmno")
                                GetLock()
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
            Catch ex As Exception
                Call TrapError(ex)
            Finally

                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try

        End Sub
        Sub RegistercloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atm.aspx');")
            End If
        End Sub
        Private Sub GetLock()
            Dim objatmlock As New BASS.BrinksArya.BusinessLogicLayer.AtmLockType
            Dim itmlock As SqlDataReader

            objatmlock.WhereClause = " where atmid=" & Request.QueryString("id")
            itmlock = objatmlock.GetAtmLock()
            If itmlock.HasRows = True Then
                lblflg.Text = 2
                lbltitle.Text = "You are modifying ATM Lock Information"
                lblmodifiedby.Text = "Modified By"
                lblmodifiedon.Text = "Modified On"

                While itmlock.Read
                    Me.txtremarks.Text = itmlock.Item("remarks")

                    Select Case itmlock.Item("isupper")
                        Case 0
                            atmlowerlockid.Value = itmlock.Item("atmlockid")
                            cbislower.Checked = True
                            If itmlock.Item("locktypeid") = 2 Then
                                If itmlock.Item("route") = 0 Then rblroutef.Checked = True
                                If itmlock.Item("route") = 1 Then rblrouter.Checked = True
                                If itmlock.Item("flm") = 0 Then rblflmf.Checked = True
                                If itmlock.Item("flm") = 1 Then rblflmr.Checked = True
                                rblmhlock.Checked = True
                                txtlowerlocksrno.Enabled = True
                                txtlowerlocksrno.Text = itmlock.Item("serial")
                            ElseIf itmlock.Item("locktypeid") = 3 Then
                                rblsnglock.Checked = True
                                txtlowerlocksrno.Enabled = True
                                txtlowerlocksrno.Text = itmlock.Item("serial")
                            Else
                                rblfixed.Checked = True
                            End If
                        Case 1
                            If itmlock.Item("locktypeid") = 2 Then
                                If itmlock.Item("route") = 0 Then rbroutef.Checked = True
                                If itmlock.Item("route") = 1 Then rbrouter.Checked = True
                                If itmlock.Item("flm") = 0 Then rbflmf.Checked = True
                                If itmlock.Item("flm") = 1 Then rbflmr.Checked = True
                                rbumhlock.Checked = True
                                txtupperlocksrno.Text = itmlock.Item("serial")
                                'shakti 08.02.2017
                                If itmlock.Item("Genration") = 1 Then

                                    Radlockgenration1.Checked = True
                                    Radlockgenration2.Checked = False

                                ElseIf itmlock.Item("Genration") = 2 Then

                                    Radlockgenration1.Checked = False
                                    Radlockgenration2.Checked = True

                                End If
                                'end

                            ElseIf itmlock.Item("locktypeid") = 3 Then

                                rbusnglock.Checked = True
                                txtupperlocksrno.Text = itmlock.Item("serial")

                                Radlockgenration1.Checked = False
                                Radlockgenration2.Checked = False
                                Radlockgenration1.Enabled = False
                                Radlockgenration2.Enabled = False


                             ElseIf itmlock.Item("locktypeid") = 4 Then

                                rbuperto.Checked = True
                                txtupperlocksrno.Text = itmlock.Item("serial")

                                Radlockgenration1.Checked = False
                                Radlockgenration2.Checked = False
                            Radlockgenration1.Enabled = False
                            Radlockgenration2.Enabled = False

			    ElseIf itmlock.Item("locktypeid") = 5 Then

                                rbuSecuram.Checked = True
                                txtupperlocksrno.Text = itmlock.Item("serial")

                                Radlockgenration1.Checked = False
                                Radlockgenration2.Checked = False
                                Radlockgenration1.Enabled = False
                                Radlockgenration2.Enabled = False

                            Else				
                            
                            rbufixed.Checked = True
                            End If
                    End Select
                End While
            Else

                lbltitle.Text = "You are adding ATM Lock Information"
                lblmodifiedby.Text = "Added By"
                lblmodifiedon.Text = "Added On"
                lblflg.Text = 2
                rbufixed.Checked = True
            End If
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False, 0)

        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approve_flg As Integer)
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim flag As Integer
            flag = 0
            Try
                If Page.IsValid = True Then


                    If objcommon.ValidateControl(Page.Validators) = True Then
                        objatm.atmid = Request.QueryString("id")
                        'code added for validate whether lock is open or not
                        Dim ds As DataSet
                        objatm.flag = 1
                        ds = objatm.GetLockStatus()
                        If (ds.Tables.Count > 1) Then
                            If (ds.Tables(0).Rows.Count > 0) Then
                                treroutine.Visible = True
                                flag = 1
                                lblroute.Text = "Lock is already open in E-Routine blow are the Lock Details , Request you to please close this and try again"
                                grdRoutine.DataSource = ds.Tables(0)
                                grdRoutine.DataBind()
                            End If
                            If (ds.Tables(1).Rows.Count > 0) Then
                                trflm.Visible = True
                                flag = 1
                                lblFlm.Text = "Lock is already open in FLM blow are the Lock Details , Request you to please close this and try again"
                                grdFLM.DataSource = ds.Tables(1)
                                grdFLM.DataBind()

                            End If
                        End If
                        If (flag = 1) Then
                            lbsubmit.Disabled = True
                            lbSave.Disabled = True
                            Return
                        Else
                            lbsubmit.Disabled = False
                            lbSave.Disabled = False
                            objatm.uisupper = 1
                            treroutine.Visible = False
                            trflm.Visible = False
                            If rbumhlock.Checked Then
                                objatm.ulocktypeid = 2
                                objatm.ulocktypecode = rbumhlock.Text
                                objatm.userial = txtupperlocksrno.Text
                                ' shakti 07.02.2017

                                If Radlockgenration1.Checked Then
                                    objatm.llocktypeGen = 1
                                Else
                                    objatm.llocktypeGen = 2
                                End If

                                ' end
                                If rbroutef.Checked Then  'to be checked from table
                                    objatm.uroute = 0
                                Else
                                    objatm.uroute = 1
                                End If

                                If rbflmf.Checked Then
                                    objatm.uflm = 0
                                Else
                                    objatm.uflm = 1
                                End If
                            ElseIf rbusnglock.Checked Then
                                objatm.ulocktypeid = 3
                                objatm.ulocktypecode = rbusnglock.Text
                                objatm.userial = txtupperlocksrno.Text
                                objatm.uroute = 5
                                objatm.uflm = 5
                            Else
                                objatm.ulocktypeid = 1
                                objatm.ulocktypecode = rbufixed.Text
                                objatm.userial = String.Empty
                                objatm.uroute = 5
                                objatm.uflm = 5
                            End If

                            If cbislower.Checked Then
                                objatm.lowerlock = 1
                            Else
                                objatm.lowerlock = 0
                            End If

                            If rblmhlock.Checked Then
                                objatm.llocktypeid = 2
                                objatm.llocktypecode = rblmhlock.Text
                                objatm.lserial = txtlowerlocksrno.Text
                              
                                If rblroutef.Checked Then       'to be checked from table
                                    objatm.lroute = 0
                                Else
                                    objatm.lroute = 1
                                End If

                                If rblflmf.Checked Then
                                    objatm.lflm = 0
                                Else
                                    objatm.lflm = 1
                                End If
                            ElseIf rblsnglock.Checked Then
                                objatm.llocktypeid = 3
                                objatm.llocktypecode = rblsnglock.Text
                                objatm.lserial = txtlowerlocksrno.Text
                                objatm.lroute = 5
                                objatm.lflm = 5
                            Else
                                objatm.llocktypeid = 1
                                objatm.llocktypecode = rblfixed.Text
                                objatm.lserial = String.Empty
                                objatm.lroute = 5
                                objatm.lflm = 5
                            End If


                            If atmlowerlockid.Value.Equals("") Then
                                objatm.atmlowerlockid = 0
                            Else
                                objatm.atmlowerlockid = atmlowerlockid.Value
                            End If
                            objatm.remarks = Me.txtremarks.Text
                            objatm.AddedBy = Session("UserId")
                            objatm.ModifiedBy = Session("UserId")

                            If rbuperto.Checked = True Then
                                objatm.lowerlock = 0
                                objatm.uisupper = 1
                                objatm.ulocktypeid = 4
                                objatm.ulocktypecode = rbuperto.Text
                                objatm.uroute = 0
                                objatm.uflm = 0
                                objatm.userial = txtupperlocksrno.Text

                                objatm.lisupper = 0
                                objatm.llocktypeid = 0
                                objatm.llocktypecode = 0
                                objatm.lroute = 0
                                objatm.lflm = 0
                                objatm.lserial = 0
                                objatm.remarks = Me.txtremarks.Text
                                objatm.llocktypeGen = 0
                            End If

                            If rbuSecuram.Checked = True Then
                                objatm.lowerlock = 0
                                objatm.uisupper = 1
                                objatm.ulocktypeid = 5
                                objatm.ulocktypecode = rbuSecuram.Text
                                objatm.uroute = 0
                                objatm.uflm = 0
                                objatm.userial = txtupperlocksrno.Text

                                objatm.lisupper = 0
                                objatm.llocktypeid = 0
                                objatm.llocktypecode = 0
                                objatm.lroute = 0
                                objatm.lflm = 0
                                objatm.lserial = 0
                                objatm.remarks = Me.txtremarks.Text
                                objatm.llocktypeGen = 0
                            End If


                            If lblflg.Text = "1" Then
                                dval = objatm.SaveLock()
                                If dval >= 0 Then
                                    lblmessage.Text = REC_ADDED
                                Else
                                    lblmessage.Text = REC_EXISTS
                                End If
                            ElseIf lblflg.Text = "2" Then
                                objatm.atmid = Request.QueryString("id")
                                dval = objatm.UpdateLock()
                                If dval >= 0 Then
                                    lblmessage.Text = REC_MODIDIED
                                Else
                                    lblmessage.Text = REC_EXISTS
                                End If
                            End If
                        End If
                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    objatm.Dispose()
                    objcommon.Dispose()
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atm.aspx")
                        End If
                    End If
                End If

            End Try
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
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub lbapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprove.ServerClick
            SubmitValue(False, 1)
        End Sub
        Private Sub lbSave_ServerClick1(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True, 0)
        End Sub

     
    End Class

End Namespace





