
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class editbempcell
        Inherits System.Web.UI.Page
        Private Editflg As String
        Public allot As String
        Private viewFlag As Boolean = True
        Private dval As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtlname As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtemployeecode As System.Web.UI.WebControls.TextBox
        Protected WithEvents rbyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbno As System.Web.UI.WebControls.RadioButton
        Protected WithEvents ddlstatus As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcombo As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator3 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtemployeelname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtemployeefname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rbverbal As System.Web.UI.WebControls.RadioButtonList
        Protected WithEvents rfvfname As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Rngddlcombo As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rngddlstatus As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents cbmhlock As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtrsp1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtrsp2 As System.Web.UI.WebControls.TextBox
        Protected WithEvents cbsnglock As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtsnglock As System.Web.UI.WebControls.TextBox
        Protected WithEvents cbfixedCheckbox2 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtpersonalno As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtquestion As System.Web.UI.WebControls.TextBox
        Protected WithEvents dvTab0 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents dvTab1 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents ddldesig As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtmname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtfname As System.Web.UI.WebControls.TextBox
        Protected WithEvents Rangevalidator1 As System.Web.UI.WebControls.RangeValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim RetVal As Integer
            Master.Page.Title = "Edit Mobile User Allocation"
            Try
                ddlbranch.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("bempcell.aspx")


                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlemployee.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        ddlcell.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Branch Employees Cell Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Me.lbldate.Text = "Alloted Date"
                                Call bindbranch()
                                ddlbranch.ClearSelection()
                                ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                Call bindcell(Session("branchid"))
                                Call bindemp(Session("branchid"))
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Branch Employees  Cell Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call bindbranch()
                                ddlbranch.ClearSelection()
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                ' Call bindcell(Session("branchid"))
                                'Call bindemp(-1)
                                Call GetValues()
                                txtdate.Attributes.Add("onChange", "return getRevoked('" & allot & "');")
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

                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('bempcell.aspx');")
            End If
        End Sub
        Public Sub bindcell(ByVal branchid As Integer)

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Cellular
            Obj.OrderBy = " Order by cellnumber"
            Obj.WhereClause = " where branchid = " & branchid
            ddlcell.DataSource = Obj.GetCellular(True)
            ddlcell.DataBind()
            Obj.Dispose()

        End Sub

        Public Sub bindemp(ByVal branchid As Integer)

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Obj.WhereClause = " where statusid=36 and branchid = " & branchid
            Obj.OrderBy = " Order by fname"
            'ddlemployee.DataSource = Obj.Getbranchemployees(True)
            ddlemployee.DataSource = Obj.Getbranchemployeesnew(True)
            ddlemployee.DataBind()
            Me.ddlemployee.Items.Insert(0, New ListItem("--Select--", 0))
            Obj.Dispose()

        End Sub
        Public Sub bindemp_ADD(ByVal branchid As Integer)

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            ' ddlemployee.DataSource = Obj.GetEmployeeForCell(branchid)
            ddlemployee.DataSource = Obj.GetEmployeeForCellnew(branchid)
            ddlemployee.DataBind()
            Me.ddlemployee.Items.Insert(0, New ListItem("--Select--", 0))
            Obj.Dispose()

        End Sub
        Public Sub bindcell_ADD(ByVal branchid As Integer)

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Cellular
            Me.ddlcell.DataSource = Obj.GetCellulerForEmployeeCell(branchid)
            Me.ddlcell.DataBind()
            Me.ddlcell.Items.Insert(0, New ListItem("--Select--", 0))
            Obj.Dispose()

        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.BranchEmpCell
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.BranchEmpCellCollection
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                obj.WhereClause = " where empcellid = " & Request.QueryString("id")
                'itm = obj.GetBranchEmpCell
                itm = obj.GetBranchEmpCellnew1()

                ddlbranch.ClearSelection()
                If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                    ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
                End If
                ddlbranch.Enabled = False
                bindemp(itm(0).branchid)
                bindcell(itm(0).branchid)
                If Not ddlemployee.Items.FindByValue(itm(0).employeeid) Is Nothing Then
                    ddlemployee.Items.FindByValue(itm(0).employeeid).Selected = True
                End If
                ddlemployee.Enabled = False

                If Not ddlcell.Items.FindByValue(itm(0).cellularid) Is Nothing Then
                    ddlcell.Items.FindByValue(itm(0).cellularid).Selected = True
                End If
                ddlcell.Enabled = False
                allot = objcommon.getBritishFormatDate(itm(0).allotedon)

                Me.lbldate.Text = "Revoke Date"
                txtdate.Text = objcommon.getBritishFormatDate(itm(0).revokedon)
                txtremarks.Text = itm(0).remarks
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                itm = Nothing
                objcommon.Dispose()
            End Try
        End Sub
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()

        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            dval = -4
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError
        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            dval = -4
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer(ERROR_PAGE)
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer(ERROR_PAGE)
        End Sub 'TrapError
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim objbranchempcell As New BrinksArya.BusinessLogicLayer.BranchEmpCell
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    objbranchempcell.empcellid = Request.QueryString("id")
                    objbranchempcell.branchid = ddlbranch.SelectedItem.Value
                    objbranchempcell.cellularid = ddlcell.SelectedItem.Value
                    objbranchempcell.employeeid = ddlemployee.SelectedItem.Value

                    If Request.QueryString("flg") = 1 Then
                        objbranchempcell.allotedon = objcommon.GetUSFormatDate(txtdate.Text)
                    Else
                        objbranchempcell.revokedon = objcommon.GetUSFormatDate(txtdate.Text)
                    End If
                    objbranchempcell.remarks = txtremarks.Text
                    objbranchempcell.AddedBy = Session("UserId")
                    objbranchempcell.ModifiedBy = Session("UserId")
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = objbranchempcell.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED

                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        ElseIf dval = -3 Then
                            lblmessage.Text = "<b><i><font color=red size=2>Cell Number is already assigned.</font></i></b>"
                        ElseIf dval = -4 Then
                            lblmessage.Text = "<b><i><font color=red size=2>Employee already have mobile number.</font></i></b>"
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = objbranchempcell.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED

                        ElseIf dval = -2 Then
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
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("bempcell.aspx")
                        End If
                    End If
                End If
                objbranchempcell.Dispose()
                objcommon.Dispose()
            End Try

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub



        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            If Editflg = "1" Or Editflg = "3" Then
                Call bindemp_ADD(ddlbranch.SelectedItem.Value)
                Call bindcell_ADD(ddlbranch.SelectedItem.Value)
            Else
                Call bindcell(ddlbranch.SelectedItem.Value)
                Call bindemp(ddlbranch.SelectedItem.Value)
            End If

        End Sub
    End Class

End Namespace
