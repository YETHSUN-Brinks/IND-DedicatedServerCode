'*******************************************************************
'Created By     : VishalSingh
'Created On     : 10/11/2005
'Modified By    : VishalSingh
'Modified On    : 10/11/2005
'Path           : /masters/escalationgroup.aspx
'Version        : 1.0
'Description    : This is a source code file of UI branch.aspx.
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

    Public Class editescalationgroup
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvcomboaccess As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtlevelno As System.Web.UI.WebControls.TextBox
        Protected WithEvents Rfvlevelno As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtemp1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Txtemp2 As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtemp3 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Txtemp4 As System.Web.UI.WebControls.TextBox

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit Esclation Group"
            Try
                ddlbranch.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("escalationgroup.aspx")
                    RegisterCloseScript()
                    Call bindbranch()
                    ddlbranch.ClearSelection()
                    If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                        ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    End If
                    'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    If RetVal <= 0 Then
                        viewFlag = False
                    Else
                        If (RetVal And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetVal And 2) / 2
                            'Session("IsEditAllowed") = (RetVal And 4) / 4
                            'Session("IsDeleteAllowed") = (RetVal And 8) / 8

                            If Editflg = "1" Or Editflg = "3" Then
                                If (RetVal And 2) / 2 Then
                                    lbltitle.Text = "You are adding Escalation Group Information"

                                    txtmodifiedby.Text = Session("UserName")
                                    txtmodifiedon.Text = CREATED_DATETIME

                                    'Call bindemp1("-1")
                                    'Call BindLevelNo(Session("branchid"))
                                    BindLevelNo(ddlbranch.SelectedItem.Value.ToString)
                                    bindemp1(ddlbranch.SelectedItem.Value.ToString)
                                    viewFlag = True
                                Else
                                    viewFlag = False
                                End If

                            ElseIf Editflg = "2" Then
                                If (RetVal And 4) / 4 Then
                                    lbltitle.Text = "You are modifying Escalation Group Information"
                                    lblmodifiedby.Text = MODIFIEDBY
                                    lblmodifiedon.Text = "Modified On"
                                    txtmodifiedby.Text = Session("UserName")
                                    txtmodifiedon.Text = CREATED_DATETIME
                                    ddlbranch.Enabled = False
                                    Call GetValues()
                                    viewFlag = True
                                Else
                                    viewFlag = False
                                End If
                            End If

                        End If
                        txtmodifiedon.Text = Now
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
                str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('escalationgroup.aspx');")
            End If
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.EscalationGroup
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.EscalationGroupCollection
            obj.WhereClause = " where escalationgroupid = " & Request.QueryString("id")
            itm = obj.Getescalationgroup()

            ddlbranch.ClearSelection()
            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If
            ddlbranch.SelectedItem.Text = itm(0).branchname

            Call BindLevelNo(ddlbranch.SelectedItem.Value.ToString)



            If Not Ddllevelno.Items.FindByValue(itm(0).escalationid) Is Nothing Then
                Ddllevelno.Items.FindByValue(itm(0).escalationid).Selected = True
            End If
            Ddllevelno.SelectedItem.Text = itm(0).escalationno


            bindemp1(ddlbranch.SelectedItem.Value.ToString)

            If Not ddlemp1.Items.FindByValue(itm(0).employeeid1) Is Nothing Then
                ddlemp1.Items.FindByValue(itm(0).employeeid1).Selected = True
            End If
            ddlemp1.SelectedItem.Text = itm(0).emp1


            If Not ddlemp2.Items.FindByValue(itm(0).employeeid2) Is Nothing Then
                ddlemp2.Items.FindByValue(itm(0).employeeid2).Selected = True
            End If
            ddlemp2.SelectedItem.Text = itm(0).emp2

            If Not ddlemp3.Items.FindByValue(itm(0).employeeid3) Is Nothing Then
                ddlemp3.Items.FindByValue(itm(0).employeeid3).Selected = True
            End If
            ddlemp3.SelectedItem.Text = itm(0).emp3


            If Not ddlemp4.Items.FindByValue(itm(0).employeeid4) Is Nothing Then
                ddlemp4.Items.FindByValue(itm(0).employeeid4).Selected = True
            End If

            ddlemp4.SelectedItem.Text = itm(0).emp4



            'If Not ddlemp1.Items.FindByValue(itm(0).employeeid1) Is Nothing Then
            '    ddlemp1.Items.FindByValue(itm(0).employeeid1).Selected = True
            'End If
            'ddlemp1.SelectedItem.Text = itm(0).emp1
            'txtlevelno.Text = itm(0).levelno
            'txtemp1.Text = itm(0).emp1
            'Txtemp2.Text = itm(0).emp2
            'txtemp3.Text = itm(0).emp3
            'Txtemp4.Text = itm(0).emp4



            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
        End Sub
       
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
           
        End Sub

        Public Sub bindemp1(ByVal branchid As String)

            Dim Objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            Objemp.WhereClause = " where branchid =" & branchid
            Objemp.OrderBy = " Order by Fname"
            ddlemp1.DataSource = Objemp.Getbranchemployees(True)
            ddlemp1.DataBind()

            ddlemp2.DataSource = Objemp.Getbranchemployees(True)
            ddlemp2.DataBind()


            ddlemp3.DataSource = Objemp.Getbranchemployees(True)
            ddlemp3.DataBind()


            ddlemp4.DataSource = Objemp.Getbranchemployees(True)
            ddlemp4.DataBind()
            Objemp.Dispose()

            
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objescalationgroup As New BrinksArya.BusinessLogicLayer.EscalationGroup
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            Try
                If Page.IsValid = True Then
                    objescalationgroup.escalationgroupid = Request.QueryString("id")
                    objescalationgroup.escalationid = Ddllevelno.SelectedItem.Value
                    objescalationgroup.employeeid1 = ddlemp1.SelectedItem.Value
                    objescalationgroup.employeeid2 = ddlemp2.SelectedItem.Value
                    objescalationgroup.employeeid3 = ddlemp3.SelectedItem.Value
                    objescalationgroup.employeeid4 = ddlemp4.SelectedItem.Value

                    objescalationgroup.branchid = ddlbranch.SelectedItem.Value

                    objescalationgroup.Remarks = txtremarks.Text
                    objescalationgroup.AddedBy = Session("UserId")
                    objescalationgroup.ModifiedBy = Session("UserId")



                    If Request.QueryString("flg") = 1 Then
                        dval = objescalationgroup.Save
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = objescalationgroup.Edit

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
                objescalationgroup.Dispose()
            End Try

        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            Dim objescalationgroup As New BrinksArya.BusinessLogicLayer.EscalationGroup
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            If Page.IsValid = True Then
                objescalationgroup.escalationgroupid = Request.QueryString("id")
                objescalationgroup.escalationid = Ddllevelno.SelectedItem.Value
                objescalationgroup.employeeid1 = ddlemp1.SelectedItem.Value
                objescalationgroup.employeeid2 = ddlemp2.SelectedItem.Value
                objescalationgroup.employeeid3 = ddlemp3.SelectedItem.Value
                objescalationgroup.employeeid4 = ddlemp4.SelectedItem.Value

                objescalationgroup.branchid = ddlbranch.SelectedItem.Value

                objescalationgroup.Remarks = txtremarks.Text
                objescalationgroup.AddedBy = Session("UserId")
                objescalationgroup.ModifiedBy = Session("UserId")
                If Request.QueryString("flg") = 1 Then
                    If objescalationgroup.Save() >= 0 Then
                        lblmessage.Text = REC_ADDED
                        Server.Transfer("escalationgroup.aspx")
                    ElseIf objescalationgroup.Save() = -1 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If

                ElseIf Request.QueryString("flg") = 2 Then
                    If objescalationgroup.Edit() >= 0 Then
                        lblmessage.Text = REC_MODIDIED
                        Server.Transfer("escalationgroup.aspx")
                    ElseIf objescalationgroup.Edit() = -1 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If

                End If
            End If

        End Sub



        'Private Sub ddlcomboaccess_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlcomboaccess.SelectedIndexChanged

        'End Sub

        Private Sub txtmodifiedon_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtmodifiedon.TextChanged

        End Sub

        Private Sub ddlemp1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlemp1.SelectedIndexChanged

        End Sub

        Private Sub Ddllevelno_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Ddllevelno.SelectedIndexChanged

        End Sub
        Public Sub BindLevelNo(ByVal branchid As String)
            Try
                Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.escalation
                Obj.WhereClause = " where branchid =" & branchid
                Obj.OrderBy = " Order by escalationno"
                Ddllevelno.DataSource = Obj.Getescalation(True)
                Ddllevelno.DataBind()
                Obj.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            BindLevelNo(ddlbranch.SelectedItem.Value.ToString)
            bindemp1(ddlbranch.SelectedItem.Value.ToString)
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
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
        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e)
            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub

    End Class

End Namespace
