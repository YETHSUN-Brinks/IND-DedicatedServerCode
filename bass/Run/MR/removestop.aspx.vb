Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class removestop
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private countflg As String
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator



        Protected WithEvents cblday As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents lbrun As System.Web.UI.WebControls.ListBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here 
            Master.Page.Title = "Remove Stop "
            If Not Page.IsPostBack Then
                Dim retval As Integer

                Try
                    Me.lbsubmit.Attributes.Add("OnClick", "return checkcblist();")
                    Me.lbSubex.Attributes.Add("OnClick", "return checkcblist();")
                    Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                    If Not Page.IsPostBack Then


                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("removestop.aspx")

                        'If Editflg = 3 Then
                        '    str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        '    str1 = str.Substring(3)
                        'End If
                        RegisterCloseScript()
                        If retval > 0 Then
                            'If Editflg = 1 Or Editflg = 3 Then
                            If (retval And 2) / 2 And (retval And 1) / 1 Then
                                Label1.Text = "Remove Stop by Master Run"
                                'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                                Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlatm.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlshift.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                cbremoveall.Visible = False
                                msrun.Visible = False
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = Now
                                bindbranch()
                                ddlbranch.ClearSelection()
                                'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                bindcustomer(Session("branchid"))
                                bindatm(-1, -1)
                                bindshift(Session("branchid"))
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                            'ElseIf Editflg = 2 Then
                            '    If (retval And 4) / 4 Then
                            '        viewflag = True
                            '    Else
                            '        viewflag = False
                            '    End If
                            '    End If
                        Else
                            viewflag = False
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
                End Try

            End If
        End Sub
        Sub RegisterCloseScript()
            'If Request.QueryString("flg") = 3 Then
            ' btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            ' Else
            btnclose.Attributes.Add("onclick", "cancelme('../../default.aspx');")
            ' End If
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub bindcustomer(ByVal branchid As Integer)

            Dim Objcustomer As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objcustomer.WhereClause = " where branchid=" & branchid
            Objcustomer.OrderBy = " order by customername"
            ddlcustomer.DataSource = Objcustomer.GetDistinctBranchCustomer(True)
            ddlcustomer.DataBind()
            Objcustomer.Dispose()

        End Sub
        Public Sub bindshift(ByVal branchid As Integer)

            Dim objshift As New BASS.BrinksArya.BusinessLogicLayer.BranchShift
            objshift.WhereClause = " where branchid= " & branchid
            objshift.OrderBy = " order by shiftname"
            ddlshift.DataSource = objshift.GetBranchShift(True)
            ddlshift.DataBind()
            objshift.Dispose()

        End Sub
        Public Sub bindatm(ByVal branchid As Integer, ByVal customerid As Integer)
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Stops
            objatm.WhereClause = " where statusid=46 and branchid= " & branchid & " and customerid =" & customerid
            objatm.OrderBy = " order by stopname"
            ddlatm.DataSource = objatm.GetStops(True)
            ddlatm.DataBind()
            objatm.Dispose()
        End Sub
        Private Sub bindcblrun(ByVal branchid As Integer, ByVal customerid As Integer, ByVal atmid As Integer, ByVal shiftid As Integer)
            Try
                Dim objbranch As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
                objbranch.WhereClause = " where branchid =" & branchid & " and customerid =" & customerid & " and atmid=" & atmid & " and shiftid=" & shiftid
                cblrun.DataSource = objbranch.GetMasterRunAtmStop()
                cblrun.DataBind()
                objbranch.Dispose()
                If cblrun.Items.Count() > 0 Then
                    cbremoveall.Visible = True
                    msrun.Visible = True
                Else
                    cbremoveall.Visible = False
                    msrun.Visible = False
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Public Sub bindatmromove(ByVal branchid As Integer, ByVal customerid As Integer, ByVal atmid As Integer, ByVal shiftid As Integer)
            Try
                'Dim obj As New User_Branch
                Dim obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                obj.WhereClause = " where branchid =" & branchid & " and customerid =" & customerid & " and atmid=" & atmid & " and shiftid=" & shiftid
                Dim sql As SqlDataReader = obj.GetMasterRunAtmRemove
                Dim str As String = ""
                ' Call bindbranch()
                While sql.Read
                    str = sql.Item("routeid")
                    'cblcheck.Items(str).Selected = True
                    objcommon.SelectItemInCheckBoxList(cblrun, str)
                End While
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub cbremoveall_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbremoveall.CheckedChanged
            If cbremoveall.Checked = True Then
                Dim item As ListItem
                For Each item In cblrun.Items
                    item.Selected = True
                Next
            Else
                Dim item As ListItem
                For Each item In cblrun.Items
                    item.Selected = False
                Next
            End If
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call bindcustomer(ddlbranch.SelectedItem.Value)
            Call bindatm(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value)
            Call bindcblrun(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value, ddlatm.SelectedItem.Value, ddlshift.SelectedItem.Value)
            Call bindshift(ddlbranch.SelectedItem.Value)
        End Sub

        Private Sub ddlcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcustomer.SelectedIndexChanged
            Call bindatm(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value)
            Call bindcblrun(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value, ddlatm.SelectedItem.Value, ddlshift.SelectedItem.Value)
        End Sub

        Private Sub ddlshift_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlshift.SelectedIndexChanged
            Call bindcblrun(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value, ddlatm.SelectedItem.Value, ddlshift.SelectedItem.Value)
        End Sub
        Private Sub ddlatm_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatm.SelectedIndexChanged
            Call bindcblrun(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value, ddlatm.SelectedItem.Value, ddlshift.SelectedItem.Value)
        End Sub
        Private Sub lbSubex_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSubex.ServerClick
            Call remove(True)
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Call remove(False)
        End Sub
        Private Sub remove(ByVal VReturn As Boolean)
            Dim objMasterAtm As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    If Not objcommon.GetControlValue(cblrun).Equals("") Then
                        objMasterAtm.masterrunids = objcommon.GetControlValue(cblrun)
                        objMasterAtm.atmid = Me.ddlatm.SelectedItem.Value
                        lblmessage.Text = ""
                        dVal = objMasterAtm.RemoveStop
                        If dVal >= 0 Then
                            Call bindcblrun(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value, ddlatm.SelectedItem.Value, ddlshift.SelectedItem.Value)
                            lblmessage.Text = "<b>Record Removed successfully</b>"
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        Server.Transfer("../../default.aspx")
                    End If
                End If
            End Try
        End Sub


    End Class

End Namespace
