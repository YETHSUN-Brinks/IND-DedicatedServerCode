Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class AddStoptoMultiMR
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private countflg As String
        Private dVal As Integer
        Private Image As String
        Protected dgItem As DataGridItem
        Public ChkBxIndex As String = ""
        Protected CheckBox As System.Web.UI.WebControls.CheckBox
        Protected DropDown As System.Web.UI.WebControls.DropDownList
        Protected txtBox As System.Web.UI.WebControls.TextBox
        Private Image_Name As String = Nothing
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
            Master.Page.Title = "Adding Stop to Multiple Run"

            If Not Page.IsPostBack Then

                Dim retval As Integer

                Try

                    Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                    If Not Page.IsPostBack Then
                        Master.Page.Title = "Adding Stop to Multiple Master Run"
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("AddStoptoMultiMR.aspx")

                        If retval <= 0 Then
                            viewflag = True
                        Else

                            If (retval And 1) / 1 Then
                                Label1.Text = "Adding Stop to Multiple Master Run"
                                btnsubmit.Attributes.Add("OnClick", " return CheckValue('cbstop');")
                                Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlstop.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlshift.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = Now
                                bindbranch()
                                ddlbranch.ClearSelection()
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                bindcustomer(Session("branchid"))
                                bindStop(-1, -1)
                                bindshift(Session("branchid"))
                            Else
                                viewflag = True
                            End If


                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
                End Try

            End If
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
        Public Sub bindStop(ByVal branchid As Integer, ByVal customerid As Integer)
            Dim stops As New BrinksArya.BusinessLogicLayer.AddAtmMR
            stops.branchid = branchid
            stops.customerid = customerid
            ddlstop.DataSource = stops.GetStopMR()
            ddlstop.DataBind()

        End Sub
        Sub GetstopInfo(ByVal stopid)
            Dim Query As String
            Dim dr As SqlDataReader
            Query = " Select routeid,servicegroupid from V_stop where stopid=" & stopid
            dr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While dr.Read
                lblroute.Text = dr("routeid")
                lblservice.Text = dr("servicegroupid")
            Loop
        End Sub
        Private Overloads Sub BindMR()
            Dim Obj As New BrinksArya.BusinessLogicLayer.AddAtmMR
            Obj.branchid = ddlbranch.SelectedItem.Value
            Obj.routeid = lblroute.Text
            Obj.shiftid = ddlshift.SelectedItem.Value
            Obj.atmid = ddlstop.SelectedItem.Value
            dgstop.DataSource = Obj.GetMRStop()
            dgstop.DataBind()
            Obj.Dispose()
        End Sub 'BindstopForMasterRun

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call bindcustomer(ddlbranch.SelectedItem.Value)
            Call bindshift(ddlbranch.SelectedItem.Value)
        End Sub

        Private Sub ddlcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcustomer.SelectedIndexChanged
            Call bindStop(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value)
        End Sub

        Private Sub ddlshift_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlshift.SelectedIndexChanged
            Call BindMR()
        End Sub
        Private Sub ddlstop_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlstop.SelectedIndexChanged
            GetstopInfo(ddlstop.SelectedItem.Value)
            Call bindshift(ddlbranch.SelectedItem.Value)
            Call BindMR()
        End Sub
        Protected Sub dgstop_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgstop.ItemDataBound
            Dim ibsort As ImageButton
            Dim at As TextBox
            Dim ddl As DropDownList
            Dim btnupdate As Button
            Dim chkb As New CheckBox
            Dim servicearray As ArrayList
            Dim lblst, lblet As Label

            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            obj.WhereClause = "where servicegroupid=" & lblservice.Text
            obj.OrderBy = " order by servicetype"
            servicearray = obj.Getservicetype
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)

                    ddl.DataSource = servicearray
                    ddl.DataBind()
                    chkb = CType(e.Item.FindControl("cbstop"), CheckBox)
                    lblst = CType(e.Item.FindControl("lblst"), Label)
                    lblet = CType(e.Item.FindControl("lblet"), Label)
                    If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")) Is Nothing Then
                        ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")).Selected = True
                    End If
                    at = CType(e.Item.FindControl("txtat"), TextBox)
                    'at.Attributes.Add("OnBlur", "return TimeTest(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnUpdate"), Button)
                    btnupdate.Attributes.Add("OnClick", "return checkcblist('" & chkb.ClientID & "','" & at.ClientID & "','" & lblst.Text & "','" & lblet.Text.Trim & "');")
                Case (ListItemType.AlternatingItem)
                    ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                    ddl.DataSource = servicearray
                    ddl.DataBind()
                    chkb = CType(e.Item.FindControl("cbstop"), CheckBox)
                    lblst = CType(e.Item.FindControl("lblst"), Label)
                    lblet = CType(e.Item.FindControl("lblet"), Label)
                    If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")) Is Nothing Then
                        ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")).Selected = True
                    End If
                    at = CType(e.Item.FindControl("txtat"), TextBox)
                    'at.Attributes.Add("OnBlur", "return TimeTest(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnUpdate"), Button)
                    btnupdate.Attributes.Add("OnClick", "return checkcblist('" & chkb.ClientID & "','" & at.ClientID & "','" & lblst.Text & "','" & lblet.Text.Trim & "');")

            End Select
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            SubmitValue(dgstop, True)
        End Sub
        Sub SubmitValue(ByVal dgatm As DataGrid, ByVal VReturn As Boolean)

            Dim obj As New BrinksArya.BusinessLogicLayer.MasterRunStop

            Try
                If Page.IsValid = True Then
                    For Each dgItem In dgatm.Items
                        ChkBxIndex = dgatm.DataKeys(dgItem.ItemIndex)
                        CheckBox = dgItem.FindControl("cbstop")
                        DropDown = dgItem.FindControl("ddlservice")
                        txtBox = dgItem.FindControl("txtat")

                        If CheckBox.Checked Then

                            obj.masterrunid = ChkBxIndex.ToString()
                            obj.stopid = ddlstop.SelectedItem.Value
                            obj.srvicetypeid = DropDown.SelectedItem.Value
                            obj.arrivaltime = txtBox.Text
                            obj.AddedBy = Session("UserId")

                            dVal = obj.Save
                            If dVal >= 0 Then
                                lblmessage.Text = REC_ADDED

                            ElseIf dVal = -2 Then
                                lblmessage.Text = REC_EXISTS
                                Exit For
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                                Exit For
                            End If

                        End If
                    Next
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    BindMR()
                End If

            End Try
        End Sub


        Protected Sub dgstop_UpdateCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgstop.UpdateCommand
            Dim ddl As DropDownList
            Dim at As TextBox
            Try
                ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                at = CType(e.Item.FindControl("txtat"), TextBox)
                Dim obj As New BrinksArya.BusinessLogicLayer.MasterRunStop
                obj.masterrunid = dgstop.DataKeys(e.Item.ItemIndex)
                obj.stopid = ddlstop.SelectedItem.Value
                obj.srvicetypeid = ddl.SelectedItem.Value
                obj.arrivaltime = at.Text
                obj.AddedBy = Session("UserId")
                dVal = obj.Save
                If dVal >= 0 Then
                    lblmessage.Text = REC_ADDED
                    BindMR()
                ElseIf dVal = -2 Then
                    lblmessage.Text = REC_EXISTS
                Else
                    lblmessage.Text = CONTACT_ADMIN
                End If
            Catch er As Exception
                Call TrapError(er)
            End Try
        End Sub
    End Class
End Namespace
