Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Public Class EditAtmLockNotOpen
        Inherits System.Web.UI.Page
        Protected WithEvents CheckAll As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cblbranch As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents cbroute As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cblroute As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents txtrundate As System.Web.UI.WebControls.TextBox
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents divroute As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents Checkbox2 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents Checkboxlist1 As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents lblrun As System.Web.UI.WebControls.Label
        Protected WithEvents lblrundate As System.Web.UI.WebControls.Label
        Protected WithEvents cblshift As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents lblatm As System.Web.UI.WebControls.Label
        Protected WithEvents cbatm As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cblatm As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents Div1 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents ddlemp As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlhrs As System.Web.UI.WebControls.DropDownList

        Protected WithEvents lblemp As Label
        Protected WithEvents lblhrs As Label
        Protected WithEvents dlatm As DataList
        Protected WithEvents lblsgsend As System.Web.UI.WebControls.Label
        Protected WithEvents ddlroute As DropDownList

        Protected WithEvents lblsgopen As System.Web.UI.WebControls.Label
        Protected WithEvents lblcenconsend As System.Web.UI.WebControls.Label
        Protected WithEvents lblcenconopen As System.Web.UI.WebControls.Label
        Protected WithEvents lblsgerror As System.Web.UI.WebControls.Label
        Protected WithEvents lblcenconerror As System.Web.UI.WebControls.Label
        Protected WithEvents lkstatus As System.Web.UI.HtmlControls.HtmlGenericControl

        Dim Editflg As String
        Private viewflag As Boolean = True
        Private countflg As String
        Private dVal As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer

            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Select Atm for Open Atm Lock"
                    ddlbranch.Focus()
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME

                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("atmlocknotopen.aspx")

                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = 1 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are Selecting Atm for not Opening Lock  "

                                bindbranch()
                                ddlbranch.ClearSelection()
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                bindcustomer(Session("branchid"))
                                bindatm(-1, -1)
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are Selecting Atm for not Opening Lock  "
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                bindbranch()
                                Call GetValues()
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
                If viewflag = False Then Server.Transfer("../../Blankpage.aspx")
            End Try



        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.DRAtmNotOpen
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DRAtmLockNotOpenColloection

            obj.WhereClause = " where locknotopenid= " & Request.QueryString("id")
            itm = obj.GetDRAtmLockNotOpen(False)


            ddlbranch.ClearSelection()
            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
                ddlbranch.Enabled = False

            End If

            bindcustomer(ddlbranch.SelectedItem.Value)
            ddlcustomer.ClearSelection()
            If Not ddlcustomer.Items.FindByValue(itm(0).customerid) Is Nothing Then
                ddlcustomer.Items.FindByValue(itm(0).customerid).Selected = True
                ddlcustomer.Enabled = False
            End If
            bindatm(itm(0).branchid, itm(0).customerid)

            ddlatm.ClearSelection()
            If Not ddlatm.Items.FindByValue(itm(0).atmid) Is Nothing Then
                ddlatm.Items.FindByValue(itm(0).atmid).Selected = True
                ddlatm.Enabled = False

            End If

            txtfromdate.Text = itm(0).fromdate
            txttodate.Text = itm(0).todate
            txtremarks.Text = itm(0).remarks

            obj.Dispose()
            itm = Nothing

        End Sub
        Sub bindbranch()
            Dim obj As New BrinksArya.BusinessLogicLayer.Branch
            ' Objbranch.WhereClause = "where shift in (" & controlvalue(cblshift) & ")"
            ' obj.WhereClause = WhereClause(False)
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()
        End Sub
        Sub bindrouno(ByVal branchid As Integer)
            Dim o As New BrinksArya.BusinessLogicLayer.DailyRun
            If branchid > 0 Then
                o.WhereClause = " where branchid=" & branchid
            End If
            ddlroute.DataSource = o.GetDailyRun(True)
            ddlroute.DataBind()
            o.Dispose()
        End Sub

        Sub bindjsinchblist()
            Dim item As ListItem
            For Each item In cblbranch.Items
                item.Attributes.Add("onchange", "anyCheck ('cblbranch');")
            Next
        End Sub
        Public Sub bindcustomer(ByVal branchid As Integer)

            Dim Objcustomer As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objcustomer.WhereClause = " where branchid=" & branchid
            ddlcustomer.DataSource = Objcustomer.GetBranchCustomer(True)
            ddlcustomer.DataBind()
            Objcustomer.Dispose()

        End Sub

        Public Sub bindatm(ByVal branchid As Integer, ByVal customerid As Integer)
            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Atm
            objatm.WhereClause = " where statusid=2 and branchid= " & branchid & " and customerid =" & customerid
            ddlatm.DataSource = objatm.GetAtm(True)
            ddlatm.DataBind()
            objatm.Dispose()

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Submit(False)
        End Sub
        Sub Submit(ByVal VReturn As Boolean)
            Dim o As New BrinksArya.BusinessLogicLayer.DRAtmNotOpen
            Dim oC As New BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            Try
                If Page.IsValid = True Then
                    o.locknotopenid = Request.QueryString("id")
                    o.atmid = ddlatm.SelectedItem.Value
                    o.fromdate = oC.GetUSFormatDate(txtfromdate.Text.Trim)
                    o.todate = oC.GetUSFormatDate(txttodate.Text.Trim)
                    o.remarks = txtremarks.Text.Trim
                    o.AddedBy = Session("userid")
                    o.ModifiedBy = Session("userid")
                    If Editflg = 1 Then
                        dval = o.Save
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            If VReturn = True Then
                                Server.Transfer("AtmLockNotOpen.aspx")
                            End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    Else
                        dval = o.Edit
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            If VReturn = True Then
                                Server.Transfer("AtmLockNotOpen.aspx")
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
                o.Dispose()
                oC.Dispose()
            End Try
        End Sub



        Private Sub TrapError(ByVal ErrException As Exception)
            dVal = -4
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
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
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer(ERROR_PAGE1)
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer(ERROR_PAGE)
        End Sub 'TrapError
        Private Sub ddlcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcustomer.SelectedIndexChanged
            Call bindatm(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Me.bindcustomer(ddlbranch.SelectedItem.Value)
        End Sub
    End Class

End Namespace
