Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class AddAtmtoMultiMR
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean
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
            Master.Page.Title = "Adding ATM to Multiple Run"

            If Not Page.IsPostBack Then

                Dim retval As Integer

                Try

                    Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                    If Not Page.IsPostBack Then
                        Master.Page.Title = "Adding Atm to Multiple Master Run"
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("AddAtmtoMultiMR.aspx")

                        If retval <= 0 Then
                            viewflag = True
                        Else

                            If (retval And 1) / 1 Then
                                Label1.Text = "Adding Atm to Multiple Master Run"
                                btnsubmit.Attributes.Add("OnClick", " return CheckValue('cbatm');")
                                'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                                Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlatm.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlshift.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                acatm.Attributes.Add("href", "javascript:viewmr('ctl00_CPH2_ddlatm');")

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
                            Else
                                viewflag = True
                            End If
                           
                       
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag) Then Server.Transfer("../../blankpage.aspx")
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
        Public Sub bindatm(ByVal branchid As Integer, ByVal customerid As Integer)
            Dim atms As New BrinksArya.BusinessLogicLayer.AddAtmMR
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.AddAtmMR
            Dim dr As New ArrayList
            atms.branchid = branchid
            atms.customerid = customerid


            ddlatm.DataSource = atms.GetAtmMR()
            ddlatm.DataBind()

        End Sub
        Sub GetAtmInfo(ByVal atmid)
            Dim Query As String
            Dim dr As SqlDataReader
            Query = " Select routeid,serviceid from t_atm where atmid=" & atmid
            dr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
            Do While dr.Read
                lblroute.Text = dr("routeid")
                lblservice.Text = dr("serviceid")
            Loop

        End Sub
        Private Overloads Sub BindMR()
            Dim Obj As New BrinksArya.BusinessLogicLayer.AddAtmMR
            Obj.branchid = ddlbranch.SelectedItem.Value
            Obj.routeid = lblroute.Text
            Obj.shiftid = ddlshift.SelectedItem.Value
            Obj.atmid = ddlatm.SelectedItem.Value
            dgatm.DataSource = Obj.GetMRAtm()
            dgatm.DataBind()
            Obj.Dispose()
        End Sub 'BindAtmForMasterRun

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

        End Sub

        Private Sub ddlcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcustomer.SelectedIndexChanged
            Call bindatm(ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value)

        End Sub

        Private Sub ddlshift_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlshift.SelectedIndexChanged
            Call BindMR() 'ddlbranch.SelectedItem.Value, ddlcustomer.SelectedItem.Value, ddlatm.SelectedItem.Value, ddlshift.SelectedItem.Value)
        End Sub
        Private Sub ddlatm_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatm.SelectedIndexChanged
            GetAtmInfo(ddlatm.SelectedItem.Value)
            Call bindshift(ddlbranch.SelectedItem.Value)
            Call BindMR()
        End Sub

        Protected Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound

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
                
                Case ListItemType.Item
                    ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                    ddl.DataSource = servicearray
                    ddl.DataBind()
                    chkb = CType(e.Item.FindControl("cbatm"), CheckBox)
                    lblst = CType(e.Item.FindControl("lblst"), Label)
                    lblet = CType(e.Item.FindControl("lblet"), Label)

                    If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")) Is Nothing Then
                        ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")).Selected = True
                    End If


                    at = CType(e.Item.FindControl("txtat"), TextBox)
                    'at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnUpdate"), Button)
                    btnupdate.Attributes.Add("OnClick", "return checkcblist('" & chkb.ClientID & "','" & at.ClientID & "','" & lblst.Text & "','" & lblet.Text.Trim & "');")


                Case (ListItemType.AlternatingItem)

                    ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                    ddl.DataSource = servicearray
                    ddl.DataBind()
                    chkb = CType(e.Item.FindControl("cbatm"), CheckBox)
                    lblst = CType(e.Item.FindControl("lblst"), Label)
                    lblet = CType(e.Item.FindControl("lblet"), Label)
                    If Not ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")) Is Nothing Then
                        ddl.Items.FindByValue(ConfigurationManager.AppSettings("serviceid")).Selected = True
                    End If


                    at = CType(e.Item.FindControl("txtat"), TextBox)
                    ' at.Attributes.Add("OnBlur", "return TestTime(" & at.ClientID & ");")
                    at.Attributes.Add("OnKeypress", ONLY_TIME)
                    btnupdate = CType(e.Item.FindControl("btnUpdate"), Button)
                    btnupdate.Attributes.Add("OnClick", "return checkcblist('" & chkb.ClientID & "','" & at.ClientID & "','" & lblst.Text & "','" & lblet.Text.Trim & "');")


            End Select
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            SubmitValue(dgatm, True)
        End Sub
        Sub SubmitValue(ByVal dgatm As DataGrid, ByVal VReturn As Boolean)

            Dim obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove

            Try
                If Page.IsValid = True Then
                    For Each dgItem In dgatm.Items
                        ChkBxIndex = dgatm.DataKeys(dgItem.ItemIndex)
                        CheckBox = dgItem.FindControl("cbatm")
                        DropDown = dgItem.FindControl("ddlservice")
                        txtBox = dgItem.FindControl("txtat")

                        If CheckBox.Checked Then

                            obj.masterrunid = ChkBxIndex.ToString()
                            obj.atmid = ddlatm.SelectedItem.Value
                            obj.servicetypeid = DropDown.SelectedItem.Value
                            obj.arrivaltime = txtBox.Text
                            obj.AddedBy = Session("UserId")

                            dVal = obj.MRAtmSave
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

        Protected Sub dgatm_UpdateCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.UpdateCommand
            Dim ddl As DropDownList
            Dim at As TextBox
            Try


                ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
                at = CType(e.Item.FindControl("txtat"), TextBox)
                Dim obj As New BrinksArya.BusinessLogicLayer.MasterRunAtmRemove

                obj.masterrunid = dgatm.DataKeys(e.Item.ItemIndex)
                obj.atmid = ddlatm.SelectedItem.Value
                obj.servicetypeid = ddl.SelectedItem.Value
                obj.arrivaltime = at.Text
                obj.AddedBy = Session("UserId")

                dVal = obj.MRAtmSave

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
