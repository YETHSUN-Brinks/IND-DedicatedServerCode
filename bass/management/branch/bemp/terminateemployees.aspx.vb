
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Namespace BASS
    Public Class terminateemployee
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dVal As Integer
        Private Image As String
        Private Image_Name As String = Nothing
        Private InterfaceName As String = Nothing
        Private eCallCount As Integer = 0
        Private eRouteCount As Integer = 0

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents lbreject As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rbyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbno As System.Web.UI.WebControls.RadioButton
        Protected WithEvents ddlcombo As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtemployeelname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtemployeefname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rbverbal As System.Web.UI.WebControls.RadioButtonList
        Protected WithEvents Rngddlcombo As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents cbmhlock As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtrsp1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtrsp2 As System.Web.UI.WebControls.TextBox
        Protected WithEvents cbsnglock As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtsnglock As System.Web.UI.WebControls.TextBox
        Protected WithEvents cbfixedCheckbox2 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtquestion As System.Web.UI.WebControls.TextBox
        Protected WithEvents dvTab0 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents dvTab1 As System.Web.UI.HtmlControls.HtmlGenericControl


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Master.Page.Title = "Edit Terminate Employee"
            Try
                
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master

                    Call VisibleButton()
                    Call RegisterCloseScript()
                    Call bindrejectreason()
                    Call GetValues()
                    Call AssigneDgPaging()
                    'Call BindeCall(Nothing)
                    'Call BindeRoute(Nothing)
                    lbltitle.Text = "Your Resign Branch Employees"
                    Me.lblmodifiedby1.Text = Session("UserName")
                    Me.lblmodifiedon1.Text = Format(Now, "dd/MM/yyyy hh:mm tt")
                    lblhotkey.Text = GlobelFunction.HotkeylistAll(401, Session("GroupId"))
                    viewFlag = True
                    Me.lbsubmit.Attributes.Add("OnClick", "return getDateTimeValidation(" & Me.hdn.ClientID & "," & Me.txtdateoftermination.ClientID & ",'Date of termination must be greater than Date of joining');")
                    Me.lbSave.Attributes.Add("OnClick", "return getDateTimeValidation(" & Me.hdn.ClientID & "," & Me.txtdateoftermination.ClientID & ",'Date of termination must be greater than Date of joining');")
                    Me.lbapprove.Attributes.Add("OnClick", "return getDateTimeValidation(" & Me.hdn.ClientID & "," & Me.txtdateoftermination.ClientID & ",'Date of termination must be greater than Date of joining');")
                    Me.lbapprovee.Attributes.Add("OnClick", "return getDateTimeValidation(" & Me.hdn.ClientID & "," & Me.txtdateoftermination.ClientID & ",'Date of termination must be greater than Date of joining');")
					
					Dim Obj As New BrinksArya.BusinessLogicLayer.branchemployees
                    Obj.WhereClause = " where atmofficer1empid=" + Request.QueryString("id").ToString()
                    If (Obj.GetCanEmpRejected() = False) Then
                        Me.lbapprove.Enabled = False
                        Me.lbapprovee.Enabled = False
                    End If
                End If

            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub AssigneDgPaging()
            'eCall
            Me.dgecall.CurrentPageIndex = 0
            Me.dgecall.PagerStyle.Mode = PagerMode.NumericPages
            Me.dgecall.PageSize = 10 'PAGE_SIZE
            Me.dgecall.PagerStyle.HorizontalAlign = HorizontalAlign.Right

            'eRoute
            Me.dgeroute.CurrentPageIndex = 0
            Me.dgeroute.PagerStyle.Mode = PagerMode.NumericPages
            Me.dgeroute.PageSize = 10 'PAGE_SIZE
            Me.dgeroute.PagerStyle.HorizontalAlign = HorizontalAlign.Right
        End Sub
        Private Sub VisibleButton()
            If Session("IsApproveAllowed") Then
                If Request.QueryString("flg") = 4 Then
                    lbapprove.Visible = True
                    lbapprovee.Visible = True
                    Me.btnapprovemr.Visible = True
                    Me.lbsubmit.Visible = False
                    Me.lbSave.Visible = False

                ElseIf Request.QueryString("flg") = 5 Then
                    lbapprove.Visible = True
                    lbapprovee.Visible = True
                    Me.btnapprovemr.Visible = True
                    Me.lbsubmit.Visible = True
                    Me.lbSave.Visible = True

                ElseIf Request.QueryString("flg") = 1 Then
                    lbapprove.Visible = True
                    lbapprovee.Visible = True
                    Me.btnapprovemr.Visible = True
                    Me.lbsubmit.Visible = True
                    Me.lbSave.Visible = True
                ElseIf Request.QueryString("flg") = 2 Then
                    lbapprove.Visible = True
                    lbapprovee.Visible = True
                    Me.btnapprovemr.Visible = True
                    Me.lbsubmit.Visible = True
                    Me.lbSave.Visible = True
                End If
            Else
                lbapprove.Visible = False
                lbapprovee.Visible = False
                Me.btnapprovemr.Visible = False
                Me.lbsubmit.Visible = True
                Me.lbSave.Visible = True
            End If

            If Session("IsRejectAllowed") Then
                If Request.QueryString("flg") = 4 Then
                    btnreject.Visible = True
                ElseIf Request.QueryString("flg") = 5 Then
                    btnreject.Visible = False
                ElseIf Request.QueryString("flg") = 1 Then
                    btnreject.Visible = False
                ElseIf Request.QueryString("flg") = 2 Then
                    btnreject.Visible = False
                Else
                    btnreject.Visible = False
                End If
            Else
                btnreject.Visible = False
            End If
        End Sub
        Private Sub bindrejectreason()
            Dim objrejreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objrejreason.WhereClause = "  where parentid=279 "
            'objrejreason.WhereClause = "  where parentid=1 "
            ddlrejectreason.DataSource = objrejreason.Get_atmrejectedreason(True)
            ddlrejectreason.DataBind()
            ddlrejectreason.Dispose()
        End Sub
        Sub bindgrid1()
            'Declaring objects of the DataTable and DataRow classes
            Dim DataTable1 As DataTable
            Dim DataRow1 As DataRow
            'Initializing the DataTable object
            DataTable1 = New DataTable
            'Adding columns to the DataTable object
            DataTable1.Columns.Add(New DataColumn("calldate", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("noofcalls", GetType(String)))
            DataTable1.Columns.Add(New DataColumn("employeeid", GetType(String)))
            'DataTable1.Columns.Add(New DataColumn("DateOfError", GetType(String)))
            'DataTable1.Columns.Add(New DataColumn("ResolvedDate", GetType(String)))
            'DataTable1.Columns.Add(New DataColumn("Status", GetType(String)))
            'Creating arrays to store cities and their respective states
            DataRow1 = DataTable1.NewRow()
            DataRow1(0) = "13/05/2007"
            DataRow1(1) = "10"
            DataRow1(2) = "1"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            DataTable1.Rows.Add(DataRow1)

            DataRow1 = DataTable1.NewRow()
            DataRow1(0) = "14/05/2007"
            DataRow1(1) = "25"
            DataRow1(2) = "2"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            DataTable1.Rows.Add(DataRow1)


            'DataRow1 = DataTable1.NewRow()
            'DataRow1(0) = "Admin"
            'DataRow1(1) = "e-Call"
            'DataRow1(2) = "Atm Site"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            'DataTable1.Rows.Add(DataRow1)

            'DataRow1 = DataTable1.NewRow()
            'DataRow1(0) = "Switch User"
            'DataRow1(1) = "e-Call"
            'DataRow1(2) = "City"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            'DataTable1.Rows.Add(DataRow1)

            'DataRow1 = DataTable1.NewRow()
            'DataRow1(0) = "User"
            'DataRow1(1) = "e-Route"
            'DataRow1(2) = "Bank"
            'DataRow1(3) = "01-SEP-2006"
            'DataRow1(4) = "01-SEP-2006"
            'DataRow1(5) = "PENDING"
            'DataTable1.Rows.Add(DataRow1)

            Me.dgecall.DataSource = New DataView(DataTable1)
            Me.dgecall.DataBind()

        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.branchemployeesCollection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Try
                obj.WhereClause = " where employeeid = " & Request.QueryString("id")
                'If Request.QueryString("flg") = 5 Then
                'itm = obj.GetTerminateEmpRejected()
                'Else
                itm = obj.Getbranchemployees()
                'End If

                If Request.QueryString("flg") = 4 Or Request.QueryString("flg") = 5 Or Request.QueryString("flg") = 2 Then
                    If Not Me.ddlrejectreason.Items.FindByValue(itm(0).terminatereasonid) Is Nothing Then
                        Me.ddlrejectreason.Items.FindByValue(itm(0).terminatereasonid).Selected = True
                    End If

                    Me.txtdateoftermination.Text = objc.getBritishFormatDate(itm(0).dateofterminate)
                    Me.txtterminationremarks.Text = itm(0).terminateremarks
                End If
                Me.lblEmpRollType.Text = itm(0).EmployeeRollType
                If lblEmpRollType.Text = "Off Roll" Then
                    lbapprove.Visible = False
                    lbapprovee.Visible = False
                Else

                End If
                Me.lblAgency.Text = itm(0).AgencyName
                Me.lblstatus.Text = itm(0).statusname

                Me.lblbranch.Text = itm(0).branchname

                Me.lbldesig.Text = IIf(itm(0).designation = "", itm(0).employeetype, itm(0).designation)

                Me.lblsubdesig.Text = IIf(itm(0).designation = "", itm(0).designation, itm(0).employeetype)


                Me.lblemployeecode.Text = itm(0).employeecode

                Me.lblfname.Text = itm(0).firstname


                Me.lbllname.Text = itm(0).lname


                Me.lblpersonalno.Text = itm(0).personalno

                Me.lblremarks.Text = itm(0).remarks

                Me.lbldateofbirth.Text = objc.getBritishFormatDate(itm(0).dateofbirth)

                Me.lbldateofjoin.Text = objc.getBritishFormatDate(itm(0).dateofjoin)
                Me.hdn.Value = objc.getBritishFormatDate(itm(0).dateofjoin)

                'Catch ex As Exception
                '   Call TrapError(ex)
            Finally
                obj.Dispose()
                itm = Nothing
            End Try
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            dVal = -1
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
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            If lblEmpRollType.Text = "On Roll" Then
                SubmitValue(1, 0)
            Else
                Call BindeCall(Nothing)
                'Call BindeRoute(Nothing)
                If eCallCount <= 0 And eRouteCount <= 0 Then
                    SubmitValue(1, 1)
                Else
                    Me.lbapprove.Enabled = False
                    Me.lbapprovee.Enabled = False
                    Me.lblmessage.Text = "<b><i><font color=red size=2>Employee has the pending assigned calls.</font></i></b>"
                End If
            End If

        End Sub
        Private Sub SubmitValue(ByVal VReturn As Integer, ByVal approve_flg As Integer)
            If Page.IsValid = True Then
                Dim objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                'Me.RegularExpressionValidator2.Visible = True
                'Me.Requiredfieldvalidator5.Visible = True
                'Me.RangeValidator1.Visible = True
                Try
                    If Page.IsValid = True Then
                        objbranchemployees.employeeid = Request.QueryString("id")
                        objbranchemployees.IsTerminate = 1
                        objbranchemployees.IsTerminateReject = 0
                        objbranchemployees.TerminateReasonId = Me.ddlrejectreason.SelectedItem.Value
                        objbranchemployees.DateOfTerminate = objcommon.GetUSFormatDate(Me.txtdateoftermination.Text)
                        objbranchemployees.TerminateRemarks = Me.txtterminationremarks.Text
                        objbranchemployees.IsApprovedTerminate = approve_flg
                        objbranchemployees.ModifiedBy = Session("UserId")
                        objbranchemployees.TerminateApprovedBy = Session("UserId")

                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 5 Or Request.QueryString("flg") = 2 Then
                            dVal = objbranchemployees.UpdateTerminateEmployee()
                            If approve_flg = 0 Then
                                If dVal >= 0 Then
                                    lblmessage.Text = REC_ADDED
                                ElseIf dVal = -1 Then
                                    lblmessage.Text = CONTACT_ADMIN
                                ElseIf dVal = -2 Then
                                    lblmessage.Text = "<b><i><font color=red size=2>Employee Is Already Terminated</font></i></b>"
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            Else
                                If dVal >= 0 Then
                                    lblmessage.Text = APPROVE_RECORD
                                    Me.btnreject.Enabled = False
                                    Me.lbapprove.Enabled = False
                                    Me.lbapprovee.Enabled = False
                                    Me.btnapprovemr.Enabled = False
                                    Me.lbsubmit.Disabled = True
                                    Me.lbSave.Disabled = True
                                    Me.btnmr.Visible = True
                                ElseIf dVal = -1 Then
                                    lblmessage.Text = CONTACT_ADMIN
                                ElseIf dVal = -2 Then
                                    lblmessage.Text = "<b><i><font color=red size=2>Employee Is Already Terminated</font></i></b>"
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If


                            End If
                        ElseIf Request.QueryString("flg") = 4 Then  'Request.QueryString("flg") = 2 Or
                            dVal = objbranchemployees.ApproveTerminateEmployee()
                            If dVal >= 0 Then
                                Me.btnreject.Visible = False
                                Me.btnmr.Visible = True
                                Me.lbapprove.Enabled = False
                                Me.lbapprovee.Enabled = False
                                Me.btnapprovemr.Enabled = False
                                lblmessage.Text = APPROVE_RECORD
                            ElseIf dVal = -1 Then
                                lblmessage.Text = CONTACT_ADMIN
                            ElseIf dVal = -2 Then
                                lblmessage.Text = "<b><i><font color=red size=2>Employee Is Already Terminated</font></i></b>"
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    objcommon.UpdateXml("BaXml/TerminateEmpReject.xml", "V_TerminateEmpRejectStatus")
                    'objcommon.UpdateTerminateEMPApproveXml()
                    objcommon.UpdateXml("BaXml/TerminateEmpApprove.xml", "V_EmpTerminateApproveStatus")
                    If dVal >= 0 Then
                        If VReturn = 1 Then
                            Server.Transfer("branchemployees.aspx")
                        ElseIf VReturn = 3 Then
                            Server.Transfer("MRemployee.aspx?flg=6&eid=" & Request.QueryString("id"))
                        End If
                    End If
                    objcommon.Dispose()
                    objbranchemployees.Dispose()
                End Try
            End If
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            If lblEmpRollType.Text = "On Roll" Then
                SubmitValue(0, 0)
            Else
                Call BindeCall(Nothing)
                'Call BindeRoute(Nothing)
                If eCallCount <= 0 And eRouteCount <= 0 Then
                    SubmitValue(0, 1)
                Else
                    Me.lbapprove.Enabled = False
                    Me.lbapprovee.Enabled = False
                    Me.lblmessage.Text = "<b><i><font color=red size=2>Employee has the pending assigned calls.</font></i></b>"
                End If
            End If


        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            ElseIf Request.QueryString("flg") = 5 Then
                btnclose.Attributes.Add("onclick", "cancelme('terminateemprejected.aspx?flg=6');")
            ElseIf Request.QueryString("flg") = 1 Then
                btnclose.Attributes.Add("onclick", "cancelme('branchemployees.aspx');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('branchemployees.aspx?flg=6');")
            End If
        End Sub
        Private Sub lbapprovee_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprovee.Click
            Call BindeCall(Nothing)
            'Call BindeRoute(Nothing)
            If eCallCount <= 0 And eRouteCount <= 0 Then
                SubmitValue(1, 1)
            Else
                Me.lbapprove.Enabled = False
                Me.lbapprovee.Enabled = False
                Me.lblmessage.Text = "<b><i><font color=red size=2>Employee has the pending assigned calls.</font></i></b>"
            End If
        End Sub
        Private Sub btnreject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnreject.Click
            Server.Transfer("rejectterminateemp.aspx?flg=1&id=" & Request.QueryString("id") & "&empname=" & Me.lblfname.Text, True)
        End Sub
        Private Sub lbapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbapprove.Click
            Call BindeCall(Nothing)
            'Call BindeRoute(Nothing)
            If eCallCount <= 0 And eRouteCount <= 0 Then
                SubmitValue(0, 1)
            Else
                Me.lbapprove.Enabled = False
                Me.lbapprovee.Enabled = False
                Me.lblmessage.Text = "<b><i><font color=red size=2>Employee has the pending assigned calls.</font></i></b>"
            End If
        End Sub
        Private Overloads Sub BindeCall(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim objCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim GetPendingCalls As New ArrayList
            'If Request.QueryString("flg") = 4 Or Request.QueryString("flg") = 5 Then
            'Obj.WhereClause = " where employeeid=" & Request.QueryString("id")
            'End If
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Obj.employeeid = Request.QueryString("id")
            Obj.DateOfTerminate = objCommon.GetUSFormatDate(Me.txtdateoftermination.Text)

            GetPendingCalls = Obj.GeteCallPendingCalls()
            Me.dgecall.DataSource = GetPendingCalls
            Me.dgecall.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Me.dgecall.PageCount, Me.dgecall.CurrentPageIndex, GetPendingCalls.Count)
            eCallCount = GetPendingCalls.Count
            If eCallCount > 0 Then Me.pnlecall.Visible = True

            GetPendingCalls.Clear()
            Obj.Dispose()
        End Sub
        Private Sub dgecall_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgecall.PageIndexChanged
            Me.dgecall.CurrentPageIndex = e.NewPageIndex
            Call BindeCall(Nothing)
        End Sub 'dgbranchemployees_PageIndexChanged
        Private Overloads Sub BindeRoute(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim objCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim GeteRoutPendingCalls As New ArrayList
            'If Request.QueryString("flg") = 4 Or Request.QueryString("flg") = 5 Then
            'Obj.WhereClause = " where employeeid=" & Request.QueryString("id")
            'End If
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Obj.employeeid = Request.QueryString("id")
            Obj.DateOfTerminate = objCommon.GetUSFormatDate(Me.txtdateoftermination.Text)

            GeteRoutPendingCalls = Obj.GeteRoutPendingCalls()
            Me.dgeroute.DataSource = GeteRoutPendingCalls
            Me.dgeroute.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition1.PageInfo(Me.dgeroute.PageCount, Me.dgeroute.CurrentPageIndex, GeteRoutPendingCalls.Count)
            eRouteCount = GeteRoutPendingCalls.Count
            If eRouteCount > 0 Then Me.pnleroute.Visible = True

            GeteRoutPendingCalls.Clear()
            Obj.Dispose()
        End Sub
        Private Sub dgeroute_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgeroute.PageIndexChanged
            Me.dgeroute.CurrentPageIndex = e.NewPageIndex
            Call BindeRoute(Nothing)
        End Sub 'dgbranchemployees_PageIndexChanged
        Public Overridable Function getdate(ByVal ddt As Date) As String
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim StrDt As String = objcommon.getBritishFormatDate(ddt)
            If StrDt.Equals("01/01/1900") Then
                StrDt = ""
            End If
            Return StrDt & " " & FormatDateTime(ddt, DateFormat.ShortTime)
            objcommon.Dispose()
        End Function
        Protected Sub btnmr_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnmr.Click
            Server.Transfer("MRemployee.aspx?flg=6&eid=" & Request.QueryString("id"))
        End Sub
        Protected Sub btnapprovemr_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnapprovemr.Click
            SubmitValue(3, 1)
        End Sub
    End Class

End Namespace
