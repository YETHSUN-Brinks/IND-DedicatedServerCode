'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/23/2005
'Modified By    : VishalSingh
'Modified On    : 09/23/2005
'Path           : /masters/editalarmcompanyemployees.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editalarmcompanyemployees.aspx
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Namespace BASS
    Public Class editalarmcompanyemployees
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Dim dval As Integer
        Protected WithEvents Dropdownlist1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents rngddlstatus As System.Web.UI.WebControls.RangeValidator

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rbverbal1 As System.Web.UI.WebControls.RadioButtonList
        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcomboaccess As System.Web.UI.WebControls.DropDownList


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            Dim retval As Integer
            Master.Page.Title = "Edit Alarm Employees Details"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record

                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("alarmCompanyemployees.aspx")
                    If retval > 0 Then
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        Me.ddlalarmcompany.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlstatus.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding Alarm Company's Employee Information"
                                Call bindstatus()
                                Call alarmcompany()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are modifying Alarm Company's Employee information"
                                Call bindstatus()
                                Call alarmcompany()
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

                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.AlarmCompEmp
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AlarmCompEmpCollection
            Try

                obj.WhereClause = " where alarmcompanyempid = " & Request.QueryString("id")
                itm = obj.GetAlarmCompanyEmp()

                If Not ddlalarmcompany.Items.FindByValue(itm(0).alarmcompanyid) Is Nothing Then
                    ddlalarmcompany.Items.FindByValue(itm(0).alarmcompanyid).Selected = True
                End If
                If Not ddlstatus.Items.FindByValue(itm(0).statusid) Is Nothing Then
                    ddlstatus.Items.FindByValue(itm(0).statusid).Selected = True
                End If

                Me.txtemployeecode.Text = itm(0).alarmcompanyempcode
                Me.txtemployeename.Text = itm(0).alarmcompanyemp
                txttelephone.Text = itm(0).telephone
                txtcellnumber.Text = itm(0).cellnumber
                Txtemail.Text = itm(0).emailid
                txtremarks.Text = itm(0).remarks

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Public Sub bindstatus()

            Dim Objstatus As New BASS.BrinksArya.BusinessLogicLayer.status
            ddlstatus.DataSource = Objstatus.GetEmpStatus(True)
            ddlstatus.DataBind()

        End Sub
        Public Sub alarmcompany()

            Dim Objalarmcompany As New BASS.BrinksArya.BusinessLogicLayer.alarmCompany
            ddlalarmcompany.DataSource = Objalarmcompany.GetalarmCompany(True)
            ddlalarmcompany.DataBind()
            Objalarmcompany.Dispose()

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjAlarmCompEmp As New BASS.BrinksArya.BusinessLogicLayer.AlarmCompEmp

            Try
                If Page.IsValid = True Then

                    ObjAlarmCompEmp.alarmcompanyempid = Request.QueryString("id")
                    ObjAlarmCompEmp.alarmcompanyid = ddlalarmcompany.SelectedItem.Value.ToString
                    ObjAlarmCompEmp.alarmcompanyempcode = txtemployeecode.Text
                    ObjAlarmCompEmp.alarmcompanyemp = txtemployeename.Text
                    ObjAlarmCompEmp.telephone = txttelephone.Text
                    ObjAlarmCompEmp.cellnumber = txtcellnumber.Text
                    ObjAlarmCompEmp.emailid = Txtemail.Text
                    ObjAlarmCompEmp.statusid = ddlstatus.SelectedItem.Value.ToString
                    ObjAlarmCompEmp.remarks = txtremarks.Text
                    ObjAlarmCompEmp.AddedBy = Session("UserId")
                    ObjAlarmCompEmp.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjAlarmCompEmp.Save

                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED

                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjAlarmCompEmp.Edit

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
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("alarmcompanyemployees.aspx")
                        End If

                    End If
                End If
            End Try
        End Sub


        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('alarmcompanyemployees.aspx');")
            End If
        End Sub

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

    End Class

End Namespace
