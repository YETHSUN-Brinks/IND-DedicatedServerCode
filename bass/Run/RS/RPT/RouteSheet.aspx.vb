Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer

Namespace BASS
    Public Class RouteSheet
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rgvgun As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Button1 As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents lblsubup As System.Web.UI.HtmlControls.HtmlInputButton

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
       
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                'lblsearch.Text = BRANCH_IDS & " and branchid = " & Session("branchid")
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Route Sheet"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("RouteSheet.aspx")
                    'Session("branchid") = 1
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                            Call bindbranch()
                            Me.hdnYear.Value = "eBass"

                            bindrun(Session("branchid"))
                            'If Session("branchid") = 1 Then
                            '    pnlBranchUser.Visible = True
                            'ElseIf Session("branchid") <> 1 Then
                            '    pnlBranchUser.Visible = False
                            'End If
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                'Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub

        Public Function GetConnectionString() As String
            Return ConfigurationManager.ConnectionStrings(Me.hdnYear.Value).ConnectionString.ToString()
        End Function

        Public Sub bindrun(ByVal branchid As Integer)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            If rundate.Text = "" Then
                rundate.Text = objcommon.getBritishFormatDate(Now())
            End If


            If rdbNormalRun.Checked = True Then
                objrslist.WhereClause = " where isfinalised = 1 and branchid =" & branchid & " AND runtypeid = 2 and rundate='" & objcommon.GetUSFormatDate(Me.rundate.Text) & "'"
                objrslist.OrderBy = " Order by runno"
                objrslist.rundate = objcommon.GetUSFormatDate(Me.rundate.Text)
                objrslist.branchid = branchid
                objrslist.runtypeid = 2
                objrslist.ConnectionString = GetConnectionString()
                ddlrunno.DataSource = objrslist.GetDailyRunForRouteSheetPrintOut(False)
                ddlrunno.DataBind()
                objrslist.Dispose()
                objcommon.Dispose()

            ElseIf rdbFLMRun.Checked = True Then
                objrslist.WhereClause = " where isfinalised = 1 and branchid =" & branchid & " AND runtypeid = 4 and rundate='" & objcommon.GetUSFormatDate(Me.rundate.Text) & "'"
                objrslist.OrderBy = " Order by runno"
                objrslist.rundate = objcommon.GetUSFormatDate(Me.rundate.Text)
                objrslist.branchid = branchid
                objrslist.runtypeid = 4
                objrslist.ConnectionString = GetConnectionString()
                ddlrunno.DataSource = objrslist.GetDailyRunForRouteSheetPrintOut(False)
                ddlrunno.DataBind()
                objrslist.Dispose()
                objcommon.Dispose()

            ElseIf rdbMiscellaneous.Checked = True Then
                objrslist.WhereClause = " where isfinalised = 1 and branchid =" & branchid & " AND runtypeid = 5 and rundate='" & objcommon.GetUSFormatDate(Me.rundate.Text) & "'"
                objrslist.OrderBy = " Order by runno"
                objrslist.rundate = objcommon.GetUSFormatDate(Me.rundate.Text)
                objrslist.branchid = branchid
                objrslist.runtypeid = 5
                objrslist.ConnectionString = GetConnectionString()
                ddlrunno.DataSource = objrslist.GetDailyRunForRouteSheetPrintOut(False)
                ddlrunno.DataBind()
                objrslist.Dispose()
                objcommon.Dispose()


            Else
                objrslist.WhereClause = " where isfinalised = 1 and branchid =" & branchid & " AND runtypeid = 6 and rundate='" & objcommon.GetUSFormatDate(Me.rundate.Text) & "'"
                objrslist.OrderBy = " Order by runno"
                objrslist.rundate = objcommon.GetUSFormatDate(Me.rundate.Text)
                objrslist.branchid = branchid
                objrslist.runtypeid = 6
                objrslist.ConnectionString = GetConnectionString()
                ddlrunno.DataSource = objrslist.GetDailyRunForRouteSheetPrintOut(False)
                ddlrunno.DataBind()
                objrslist.Dispose()
                objcommon.Dispose()
            End If
        End Sub

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            'Dim str As String = "<script language=JavaScript> window.open(ViewRouteSheet.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&runno='" & IIf(Me.ddlrunno.SelectedItem.Value = "", 0, Me.ddlrunno.SelectedItem.Value) & "'" & "&rundate=" & Me.rundate.Text & "); </script>"
            'Dim str As String = "<script language=JavaScript> window.open('ViewRouteSheet.aspx?style=') </script>"
            'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "MyKey", str)
            Dim Routeids As String = GetId(Me.ddlrunno, 0)
            If String.IsNullOrEmpty(rundate.Text) Then
                lblErrMsgVendor.Visible = True
                lblErrMsgVendor.Text = "Please enter Rundate. "
            ElseIf ddlbranch.SelectedIndex = 0 Then
                lblErrMsgVendor.Visible = True
                lblErrMsgVendor.Text = "Please select Branch. "
            ElseIf String.IsNullOrEmpty(Routeids) Or Routeids = "0" Then
                lblErrMsgVendor.Visible = True
                lblErrMsgVendor.Text = "Please select atleast one route. "
            Else
                lblErrMsgVendor.Visible = False
                Dim rptType As String = ""
                'If Session("branchid") = 1 Then
                '    If rdbNew.Checked = True Then
                '        rptType = "SSRSRouteSheet"
                '    ElseIf rdbOld.Checked = True Then
                '        rptType = "CryRouteSheet"
                '    End If
                'ElseIf Session("branchid") <> 1 Then
                '    rptType = "SSRSRouteSheet"
                'End If

                If rdbBlank.Checked = True Then
                    rptType = "Blank"
                ElseIf rdbCompleted.Checked = True Then
                    rptType = "Completed"
                End If

                Dim RunType As String
                If rdbHolidayRun.Checked = True Then
                    RunType = "HR"
                Else
                    RunType = "NR"
                End If



                Server.Transfer("ViewRouteSheet.aspx?style=" & ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&routeids=" & Routeids & "&rundate=" & Me.rundate.Text & "&rpttype=" & rptType & "&RunType=" & RunType & "&yr=" & hdnYear.Value)
            End If
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call bindrun(ddlbranch.SelectedItem.Value)
        End Sub

        Private Function GetId(ByVal CheckBoxList As CheckBoxList, ByVal flg As Integer) As String
            Dim i, j As Integer
            Dim Str As String = Nothing
            Dim Id As String = Nothing
            Dim Id1 As String = Nothing
            For i = 0 To CheckBoxList.Items.Count - 1
                If CheckBoxList.Items(i).Selected = True Then
                    Str = Str & "," & CheckBoxList.Items(i).Value
                End If
            Next
            If Str Is Nothing Then
                If flg = 1 Then
                    For j = 0 To CheckBoxList.Items.Count - 1
                        Id1 = Id1 & "," & CheckBoxList.Items(j).Value
                    Next
                    If Len(Id1) <= 0 Then
                        Id = 0
                    Else
                        Id = Right(Id1, Len(Id1) - 1)
                    End If
                Else
                    Id = 0
                End If
            Else
                Id = Right(Str, Len(Str) - 1)
            End If
            Return Id
        End Function

        Protected Sub rundate_TextChanged(sender As Object, e As System.EventArgs) Handles rundate.TextChanged

            Dim objCommon As New Common()
            objCommon.RunDate = objCommon.GetUSFormatDate(Me.rundate.Text)
            hdnYear.Value = objCommon.getArchiveYearForDBConnection(ConfigurationManager.ConnectionStrings("connectionString").ToString())
            objCommon.Dispose()

            Call bindrun(ddlbranch.SelectedItem.Value)
        End Sub

        Protected Sub rdbNormalRun_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbNormalRun.CheckedChanged
            Call bindrun(ddlbranch.SelectedItem.Value)
        End Sub

        Protected Sub rdbHolidayRun_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbHolidayRun.CheckedChanged
            Call bindrun(ddlbranch.SelectedItem.Value)
        End Sub

        Protected Sub rdbFLMRun_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbFLMRun.CheckedChanged
            Call bindrun(ddlbranch.SelectedItem.Value)
        End Sub

        Protected Sub rdbMiscellaneous_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbMiscellaneous.CheckedChanged
            Call bindrun(ddlbranch.SelectedItem.Value)
        End Sub
    End Class
    ' Server.Transfer("ViewRouteSheet.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & Me.ddlbranch.SelectedValue.ToString & "&runno='" & IIf(Me.ddlrunno.SelectedItem.Value = "", 0, Me.ddlrunno.SelectedItem.Text) & "'&rundate=" & Me.rundate.Text)
    'Server.Transfer("ViewEBillGeneralCancelReport.aspx?style=" & Me.ddlviewin.SelectedItem.Text & "&fromdate=" & IIf(Me.txtfromdate.Text.Trim.Equals(""), "", Me.txtfromdate.Text) & "&todate=" & IIf(Me.txttodate.Text.Trim.Equals(""), "", Me.txttodate.Text))
End Namespace
