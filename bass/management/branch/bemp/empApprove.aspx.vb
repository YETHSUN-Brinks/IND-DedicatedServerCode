Imports System.Data
Imports System.Data.SqlClient
Imports BASS

Namespace BASS
    Partial Class empApprove
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag, flg As Boolean
        Dim flag As Integer
        Dim ddl, ddldes, ddlstat, ddldesig As DropDownList
        Dim lblbranchid, lblstatusid, lblparentid, lblemployeetypeid As Label
        Dim txtemployeecode, txtdateofjoin, txtdateofbirth, txtpersonalno, txtlname, txtmname As TextBox

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Master.Page.Title = "Employee Details"
            Me.lbsms.Text = ""

            Try

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("empApprove.aspx")
                    Me.lbsms.Text = ""


                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            flag = Request.QueryString("flg")
                            EmployeesGridView.PageIndex = 0
                            EmployeesGridView.PageSize = 20 'PAGE_SIZE
                            EmployeesGridView.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call bindbranch()
                            lblsearch.Text = Session("BRANCH_IDS") & " and isapproved=0 "
                            Call Bindbranchemployees("firstname")
                            'GetValues(1)
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
            If Session("CheckApprove") = 1 Then
                Me.lbsms.Text = "Record Approved Successfully"
                Session("CheckApprove") = 0
            Else
                lbsms.Visible = False
            End If
        End Sub ''Page_Load
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Public Function GetDate(ByVal Date1 As Date) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Public Function CheckApprive(ByVal isapprove As Integer) As Boolean
            If isapprove = 0 Then
                If Session("IsApproveAllowed") Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        End Function
        Private Overloads Sub Bindbranchemployees(ByVal ComandName As String)
            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
         
            Objbranchemployees.WhereClause = lblsearch.Text
            'End If
            Dim sortimage As New ImageButton

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objbranchemployees.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objbranchemployees.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If


            Dim GetEmp As ArrayList = Objbranchemployees.Getbranchemployees
            EmployeesGridView.DataSource = GetEmp
            EmployeesGridView.DataBind()
            Call PagePosition.PageInfo(EmployeesGridView.PageCount, EmployeesGridView.PageIndex, GetEmp.Count)
            Objbranchemployees.Dispose()

        End Sub
        Private Property SortOrder() As String
            Get
                Dim o As Object = ViewState("SortOrder")
                If o Is Nothing Then
                    Return [String].Empty
                End If
                Return CStr(o)
            End Get
            Set(ByVal Value As String)
                If Value = SortOrder Then
                    ' same as current sort file, toggle sort direction
                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property
       
        Private Property SortAscending() As Boolean

            Get
                Dim o As Object = ViewState("SortAscending")
                If o Is Nothing Then
                    Return True
                End If
                Return CBool(o)
            End Get

            Set(ByVal Value As Boolean)
                ViewState("SortAscending") = Value
            End Set

        End Property
        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub EmployeesGridView_PageIndexChanged(ByVal sender As Object, ByVal e As GridViewPageEventArgs)
            EmployeesGridView.PageIndex = e.NewPageIndex

            Call Bindbranchemployees(Nothing)
        End Sub

        Protected Sub EmployeesGridView_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles EmployeesGridView.PageIndexChanging
            EmployeesGridView.PageIndex = e.NewPageIndex

            Call Bindbranchemployees(Nothing)
        End Sub

        Protected Sub EmployeesGridView_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles EmployeesGridView.RowCommand

            If e.CommandName = "Approve" Then
                Me.lbsms.Text = ""
                Dim selectedIndex As Integer = CInt(e.CommandArgument.ToString())
                Call GetValues(selectedIndex)
                Call GetReadOnlyMode()
            End If

            If e.CommandName = "Select" Then
                Me.lbsms.Text = ""
                Dim selectedIndex As Integer = CInt(e.CommandArgument.ToString())
                'Dim str As String = gridView.SelectedValue.ToString  'EmployeesGridView.SelectedDataKey.Value.ToString() 'Me.EmployeesGridView.SelectedValue.ToString()
                Call GetValues(selectedIndex)

            End If

        End Sub

        Protected Sub EmployeesGridView_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles EmployeesGridView.RowDataBound
            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim addButton As ImageButton = CType(e.Row.Cells(0).Controls(0), ImageButton)
                Dim addButton1 As ImageButton = CType(e.Row.Cells(1).Controls(0), ImageButton)
                Dim lblisaterminate As String = CType(e.Row.FindControl("lblisaterminate"), Label).Text
                Dim lblisterminate As Label = CType(e.Row.FindControl("lblisterminate"), Label)
                Dim lblrej As Label = CType(e.Row.FindControl("lblrej"), Label)
                Dim lblapp As Label = CType(e.Row.FindControl("lblapp"), Label)
                Dim srt1 = addButton1.CommandName
                addButton.Visible = CheckApprive(lblapp.Text)
                addButton1.Visible = ChkIsApprovedTerminate(Session("IsEditAllowed"), lblisaterminate, lblisterminate.Text, lblrej.Text)

            End If

        End Sub
        Protected Sub EmployeesGridView_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles EmployeesGridView.Sorting

            If SortDirection.Ascending = 0 Then
                e.SortDirection = SortDirection.Descending
                Call Bindbranchemployees(e.SortExpression)
            Else
                e.SortDirection = SortDirection.Ascending
                Call Bindbranchemployees(e.SortExpression)

            End If
        End Sub
        Private Sub GetValues(ByVal empid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            obj.WhereClause = " where employeeid = " & Me.EmployeesGridView.DataKeys(empid).Value 'empid
            Dim GetEmp As ArrayList = obj.Getbranchemployees
            Me.EmployeeFormView.DefaultMode = FormViewMode.Edit
            Me.EmployeeFormView.DataSource = GetEmp
            EmployeeFormView.DataBind()
        End Sub
        Public Sub binddes(ByVal employeetypeid As Integer, ByVal ddldesig As DropDownList)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Designation
            Obj.WhereClause = "where parentid=" & employeetypeid
            ddldesig.DataSource = Obj.Getdesignation(True)
            ddldesig.DataBind()
            Obj.Dispose()
        End Sub
        Protected Sub ddldes_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim ddldesi As DropDownList = CType(EmployeeFormView.FindControl("ddldes"), DropDownList)
            Dim ddldesign As DropDownList = CType(EmployeeFormView.FindControl("ddldesig"), DropDownList)
            binddes(ddldesi.SelectedValue, ddldesign)
        End Sub
        Sub GetReadOnlyMode()
            'Dim ddl As DropDownList = CType(EmployeeFormView.FindControl("ddlbr"), DropDownList)
            'Dim ddldes As DropDownList = CType(EmployeeFormView.FindControl("ddldes"), DropDownList)
            'Dim ddlstat As DropDownList = CType(EmployeeFormView.FindControl("ddlstat"), DropDownList)
            'Dim ddldesig As DropDownList = CType(EmployeeFormView.FindControl("ddldesig"), DropDownList)
            Dim lbldesignation As Label = CType(EmployeeFormView.FindControl("lbldesignation"), Label)
            lbldesignation.Text = ddldes.SelectedItem.Text
            lbldesignation.Visible = True
            ddldes.Visible = False
            Dim lblsubdesg As Label = CType(EmployeeFormView.FindControl("lblsubdesg"), Label)
            lblsubdesg.Visible = True
            ddldesig.Visible = False
            txtdateofjoin = CType(EmployeeFormView.FindControl("txtdateofjoin"), TextBox)
            txtdateofjoin.Visible = False
            Dim lbstatus As Label = CType(EmployeeFormView.FindControl("lbstatus"), Label)
            lbstatus.Text = ddlstat.SelectedItem.Text
            ddlstat.Visible = False
            lbstatus.Visible = True
            txtdateofbirth = CType(EmployeeFormView.FindControl("txtdateofbirth"), TextBox)
            txtdateofbirth.Visible = False
            txtpersonalno = CType(EmployeeFormView.FindControl("txtpersonalno"), TextBox)
            txtpersonalno.Visible = False
            txtlname = CType(EmployeeFormView.FindControl("txtlname"), TextBox)
            txtlname.Visible = False
            txtmname = CType(EmployeeFormView.FindControl("txtmname"), TextBox)
            txtmname.Visible = False
            txtfname = CType(EmployeeFormView.FindControl("txtfname"), TextBox)
            txtfname.Visible = False
            txtemployeecode = CType(EmployeeFormView.FindControl("txtemployeecode"), TextBox)
            txtemployeecode.Visible = False
            Dim lbsubmit As Button = CType(EmployeeFormView.FindControl("btnsubmit"), Button)
            Dim lbltitle As Label = CType(EmployeeFormView.FindControl("lbltitle"), Label)
            Dim btnreject As Button = CType(EmployeeFormView.FindControl("btnreject"), Button)
            ddl.Visible = False
            Dim lblemployeecode As Label = CType(EmployeeFormView.FindControl("lblemployeecode"), Label)
            lblemployeecode.Visible = True
            Dim lblfirstname As Label = CType(EmployeeFormView.FindControl("lblfirstname"), Label)
            lblfirstname.Visible = True
            Dim lblmname As Label = CType(EmployeeFormView.FindControl("lblmname"), Label) '
            lblmname.Visible = True
            Dim lbltxtbranch As Label = CType(EmployeeFormView.FindControl("lbltxtbranch"), Label)
            lbltxtbranch.Visible = True
            Dim lbllname As Label = CType(EmployeeFormView.FindControl("lbllname"), Label)
            lbllname.Visible = True
            Dim lblpersonalno As Label = CType(EmployeeFormView.FindControl("lblpersonalno"), Label)
            lblpersonalno.Visible = True
            Dim lbldatejoin As Label = CType(EmployeeFormView.FindControl("lbldatejoin"), Label)
            lbldatejoin.Visible = True
            Dim lbldatebirth As Label = CType(EmployeeFormView.FindControl("lbldatebirth"), Label)
            lbldatebirth.Visible = True


            If Session("IsRejectAllowed") Then
                btnreject.Visible = True
            Else
                btnreject.Visible = False

            End If
            lbltitle.Text = "You are Approving Branch Employees Information"
            ddldesig.Enabled = False
            ddl.Enabled = False
            ddldes.Enabled = False
            ddlstat.Enabled = False
            txtdateofjoin.Enabled = False
            txtdateofbirth.Enabled = False
            txtpersonalno.Enabled = False
            txtlname.Enabled = False
            txtmname.Enabled = False
            txtfname.Enabled = False
            txtemployeecode.Enabled = False
            lbsubmit.Visible = False


        End Sub
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                strQuery.Append(Session("BRANCH_IDS"))
                If Not txtempcode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE employeecode like '%" & ObjCommon.StringHandler(txtempcode.Text.Trim) & "%'") Else strQuery.Append(" and employeecode like '%" & ObjCommon.StringHandler(txtempcode.Text.Trim) & "%'")
                End If
                If Not txtfname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE firstname like '%" & ObjCommon.StringHandler(txtfname.Text.Trim) & "%'") Else strQuery.Append(" and firstname like '%" & ObjCommon.StringHandler(txtfname.Text.Trim) & "%'")
                End If

                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If


                lblsearch.Text = strQuery.ToString & " and isapproved=0 "

                Call Bindbranchemployees(Nothing)
            Catch er As Exception

            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs)
            SubmitValue(True, 0)
           
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean, ByVal approve_flg As Integer)
            Dim dval As Integer
            If Page.IsValid = True Then
                Dim objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    If Page.IsValid = True Then
                        objbranchemployees.employeeid = Me.EmployeeFormView.SelectedValue.ToString
                        objbranchemployees.employeecode = CType(EmployeeFormView.FindControl("txtemployeecode"), TextBox).Text
                        objbranchemployees.firstname = CType(EmployeeFormView.FindControl("txtfname"), TextBox).Text
                        objbranchemployees.lname = CType(EmployeeFormView.FindControl("txtlname"), TextBox).Text

                        If approve_flg = 1 Then
                            objbranchemployees.statusid = ConfigurationManager.AppSettings("EmpActive")
                        Else
                            objbranchemployees.statusid = ConfigurationManager.AppSettings("EmpNotActive")
                        End If

                        objbranchemployees.branchid = CType(EmployeeFormView.FindControl("ddlbr"), DropDownList).SelectedItem.Value
                        objbranchemployees.employeetypeid = CType(EmployeeFormView.FindControl("ddldesig"), DropDownList).SelectedItem.Value

                        objbranchemployees.personalno = CType(EmployeeFormView.FindControl("txtpersonalno"), TextBox).Text
                        objbranchemployees.mname = CType(EmployeeFormView.FindControl("txtmname"), TextBox).Text
                        objbranchemployees.dateofbirth = objcommon.GetUSFormatDate(CType(EmployeeFormView.FindControl("txtdateofbirth"), TextBox).Text)
                        objbranchemployees.dateofjoin = objcommon.GetUSFormatDate(CType(EmployeeFormView.FindControl("txtdateofjoin"), TextBox).Text)

                        objbranchemployees.Remarks = CType(EmployeeFormView.FindControl("txtremarks"), TextBox).Text
                        objbranchemployees.AddedBy = Session("UserId")
                        objbranchemployees.ModifiedBy = Session("UserId")
                        objbranchemployees.approvedby = Session("UserId")
                        objbranchemployees.isapproved = approve_flg

                        If approve_flg = 0 Then
                            dval = objbranchemployees.Edit()
                            If dval >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                                Bindbranchemployees("firstname")
                                Me.lbsms.Text = ""

                            ElseIf dval = -1 Then
                                lblmessage.Text = REC_EXISTS

                            Else
                                lblmessage.Text = CONTACT_ADMIN

                            End If
                        ElseIf approve_flg = 1 Then
                            dval = objbranchemployees.Approve()

                            If dval >= 0 Then


                                Dim jscript1 As String
                                jscript1 = "<script language=JavaScript>window.location.href=window.location.href<" & "/" & "script>"
                                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript1)

                                Bindbranchemployees("firstname")

                                Me.EmployeesGridView.SelectedIndex = -1
                                Me.lbsms.Text = ""
                                Session("CheckApprove") = 1

                            ElseIf dval = -1 Then
                                lbsms.Text = "Employee already been Approved"
                                Bindbranchemployees("firstname")

                            Else
                                lblmessage.Text = CONTACT_ADMIN
                                Bindbranchemployees("firstname")
                            End If

                        End If
                    End If
                Catch ex As Exception
                    ' Call TrapError(ex)
                Finally

                  
                    objcommon.UpdateEMPXml()
                    objcommon.UpdateEMPApproveXml()
                    objcommon.UpdateXml("BaXml/TerminateEmpApprove.xml", "V_EmpTerminateApproveStatus")


                    If dval >= 0 Then
                        If VReturn = True Then
                            objbranchemployees.Dispose()
                            objcommon.Dispose()

                        End If
                    End If
                    objcommon.Dispose()
                    objbranchemployees.Dispose()

                End Try

            End If

            ' lblmessage.Text = "Record Approved Successfully"

        End Sub
      

        Protected Sub EmployeeFormView_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployeeFormView.DataBound
            ddl = CType(EmployeeFormView.FindControl("ddlbr"), DropDownList)
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim Objdesg As New BASS.BrinksArya.BusinessLogicLayer.Designation
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            'Dim ddl As DropDownList = CType(EmployeeFormView.FindControl("ddlbr"), DropDownList)
            ddldes = CType(EmployeeFormView.FindControl("ddldes"), DropDownList)
            ddlstat = CType(EmployeeFormView.FindControl("ddlstat"), DropDownList)
            ddldesig = CType(EmployeeFormView.FindControl("ddldesig"), DropDownList)
            lblbranchid = CType(EmployeeFormView.FindControl("lblbranchid"), Label)
            lblstatusid = CType(EmployeeFormView.FindControl("lblstatusid"), Label)
            lblparentid = CType(EmployeeFormView.FindControl("lblparentid"), Label)
            lblemployeetypeid = CType(EmployeeFormView.FindControl("lblemployeetypeid"), Label)
            Dim txtmodifiedon As TextBox = CType(EmployeeFormView.FindControl("txtmodifiedon"), TextBox)
            Dim txtmodifiedby As TextBox = CType(EmployeeFormView.FindControl("txtmodifiedby"), TextBox)
            Dim lbltitle As Label = CType(EmployeeFormView.FindControl("lbltitle"), Label)
            Dim btnsubmit As Button = CType(EmployeeFormView.FindControl("btnsubmit"), Button)
            Dim dateofbirth As TextBox = CType(EmployeeFormView.FindControl("txtdateofbirth"), TextBox)
          
            btnsubmit.Attributes.Add("OnClick", "return getdateValidate" + "('EmployeeFormView_txtdateofjoin','EmployeeFormView_txtdateofbirth');")

            txtmodifiedby.Text = Session("UserName")
            txtmodifiedon.Text = Now
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddl.DataSource = Objbranch.Getbranch(True)
            ddl.DataBind()
            ddl.ClearSelection()
            If Not ddl.Items.FindByValue(lblbranchid.Text) Is Nothing Then
                ddl.Items.FindByValue(lblbranchid.Text).Selected = True
            End If
            obj.WhereClause = "where parentid=0"
            Dim arr As ArrayList = Objdesg.Getdesignation(True)
            ddldes.DataSource = arr
            ddldesig.DataSource = arr
            ddldes.DataBind()
            ddldesig.DataBind()

            lbltitle.Text = "You are Modifying Branch Employees Information"
            If Not ddldes.Items.FindByValue(lblparentid.Text) Is Nothing Then
                ddldes.Items.FindByValue(IIf(lblparentid.Text = 0, lblemployeetypeid.Text, lblparentid.Text)).Selected = True
            End If

            Call binddes(IIf(lblparentid.Text = 0, lblemployeetypeid.Text, lblparentid.Text), ddldesig)

            If Not ddldesig.Items.FindByValue(lblemployeetypeid.Text) Is Nothing Then
                ddldesig.Items.FindByValue(lblemployeetypeid.Text).Selected = True
            End If

            Dim objStatus As New BASS.BrinksArya.BusinessLogicLayer.status
            objStatus.WhereClause = " where parentid=35"
            ddlstat.DataSource = objStatus.Getallstatus(True)
            ddlstat.DataBind()
            If Not ddlstat.Items.FindByValue(lblstatusid.Text) Is Nothing Then
                ddlstat.Items.FindByValue(lblstatusid.Text).Selected = True
            End If
        End Sub


        Protected Sub EmployeeFormView_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewCommandEventArgs) Handles EmployeeFormView.ItemCommand
            Session("CheckApprove") = 0
            If e.CommandName = "Submit" Then
                SubmitValue(False, 0)

            End If
            If e.CommandName = "Approve" Then

                SubmitValue(False, 1)

            End If
            If e.CommandName = "Reject" Then
                Server.Transfer("rejectemp.aspx?flg=1&id=" & Me.EmployeeFormView.SelectedValue.ToString & "&empname=" & CType(EmployeeFormView.FindControl("txtfname"), TextBox).Text)
            End If


        End Sub
        Public Function ChkIsTerminate(ByVal VisibleFlag As Boolean, ByVal statusid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal isapproved As Integer, ByVal isapprovedterminate As Integer) As Boolean
            Dim chk As Boolean
            If VisibleFlag Then
                If statusid = ConfigurationManager.AppSettings("EmpActive") Then
                    If isapproved = 1 Then
                        If isterminate = 0 Then
                            If isapprovedterminate = 0 Then
                                If isterminatereject = 0 Then
                                    chk = True
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If chk = True Then
                Return True
            Else
                Return False
            End If
        End Function
        Public Function ChkIsTerminateApprove(ByVal VisibleFlag As Boolean, ByVal statusid As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer, ByVal isapproved As Integer, ByVal isapprovedterminate As Integer) As Boolean
            Dim chk As Boolean
            If VisibleFlag Then
                If statusid = ConfigurationManager.AppSettings("EmpActive") Then
                    If isapproved = 1 Then
                        If isterminate = 1 Then
                            If isapprovedterminate = 0 Then
                                If isterminatereject = 0 Then
                                    chk = True
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If chk = True Then
                Return True
            Else
                Return False
            End If
        End Function
        Public Function ChkIsApprovedTerminate(ByVal VisibleFlag As Boolean, ByVal isapprovedterminate As Integer, ByVal isterminate As Integer, ByVal isterminatereject As Integer) As Boolean
            Dim chk As Boolean
            If VisibleFlag Then
                If isterminate = 0 And isterminatereject = 0 Then
                    If isapprovedterminate = 0 Then
                        chk = True
                    End If
                End If
            End If

            If chk = True Then
                Return True
            Else
                Return False
            End If
        End Function

        
    End Class
End Namespace
